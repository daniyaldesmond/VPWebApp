using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using EmployeeManagement.Repositories;
using EmployeeManagement.Services;
using EmployeeManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Authorize]
    public class PayrollController : Controller
    {
        private readonly IPayrollService _payrollService;
        private readonly IPayrollRepository _payrollRepo;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public PayrollController(
            IPayrollService payrollService,
            IPayrollRepository payrollRepo,
            IEmployeeRepository employeeRepo,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _payrollService = payrollService;
            _payrollRepo = payrollRepo;
            _employeeRepo = employeeRepo;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            if (User.IsInRole("Admin"))
            {
                var payrolls = await _payrollRepo.GetAllAsync();
                return View("IndexAdmin", payrolls);
            }
            else
            {
                if (!user.EmployeeId.HasValue) return RedirectToAction("AccessDenied", "Account");
                var payrolls = await _payrollRepo.GetByEmployeeIdAsync(user.EmployeeId.Value);
                return View("IndexEmployee", payrolls);
            }
        }

        public async Task<IActionResult> History()
        {
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Generate(int month, int year)
        {
            try
            {
                var activeEmployees = await _employeeRepo.GetAllActiveAsync();
                int generatedCount = 0;

                foreach (var emp in activeEmployees)
                {
                    var existing = await _payrollRepo.GetByEmployeeAndMonthYearAsync(emp.Id, month, year);
                    if (existing == null)
                    {
                        var basic = emp.Salary / 12;
                        // Default allocations: allowances (10%), deductions (5%)
                        var allowance = Math.Round(basic * 0.1m, 2);
                        var deduction = Math.Round(basic * 0.05m, 2);

                        await _payrollService.GenerateMonthlyPayrollAsync(emp.Id, month, year, allowance, deduction);
                        generatedCount++;
                    }
                }

                return Json(new { success = true, message = $"Successfully generated {generatedCount} payroll sheets for {month:D2}/{year}!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Pay(int id)
        {
            var payroll = await _payrollRepo.GetByIdAsync(id);
            if (payroll == null) return Json(new { success = false, message = "Payroll record not found." });

            if (payroll.Status == "Paid")
            {
                return Json(new { success = false, message = "Payroll has already been processed." });
            }

            payroll.Status = "Paid";
            payroll.PaymentDate = DateTime.Now;
            await _payrollRepo.UpdateAsync(payroll);

            return Json(new { success = true, message = "Payroll marked as Paid successfully!" });
        }

        [HttpGet]
        public async Task<IActionResult> DownloadPayslip(int id)
        {
            var payroll = await _payrollRepo.GetByIdAsync(id);
            if (payroll == null) return NotFound();

            if (User.IsInRole("Employee") && !User.IsInRole("Admin"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null || user.EmployeeId != payroll.EmployeeId)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
            }

            var pdfBytes = _payrollService.GeneratePayslipPdf(payroll);
            var filename = $"Payslip_{payroll.Employee?.LastName}_{payroll.Month:D2}_{payroll.Year}.pdf";
            return File(pdfBytes, "application/pdf", filename);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetCreateOrEditModal(int id)
        {
            var payroll = await _payrollRepo.GetByIdAsync(id);
            if (payroll == null) return NotFound();
            return PartialView("_CreateEditModal", payroll);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Payroll model)
        {
            if (ModelState.IsValid)
            {
                var existing = await _payrollRepo.GetByIdAsync(model.Id);
                if (existing == null) return Json(new { success = false, message = "Payroll record not found." });

                existing.Allowances = model.Allowances;
                existing.Deductions = model.Deductions;
                existing.NetSalary = existing.BasicSalary + model.Allowances - model.Deductions;

                await _payrollRepo.UpdateAsync(existing);
                return Json(new { success = true, message = "Payroll adjustments saved successfully!" });
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return Json(new { success = false, message = string.Join(" ", errors) });
        }
    }
}
