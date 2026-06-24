using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using EmployeeManagement.Repositories;
using EmployeeManagement.Services;
using EmployeeManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IDepartmentRepository _departmentRepo;
        private readonly IExcelExportService _excelExportService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly AppDbContext _context;

        public EmployeeController(
            IEmployeeRepository employeeRepo,
            IDepartmentRepository departmentRepo,
            IExcelExportService excelExportService,
            IWebHostEnvironment webHostEnvironment,
            AppDbContext context)
        {
            _employeeRepo = employeeRepo;
            _departmentRepo = departmentRepo;
            _excelExportService = excelExportService;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _employeeRepo.GetAllActiveAsync();
            ViewBag.Departments = await _departmentRepo.GetAllAsync();
            return View(employees);
        }

        [AllowAnonymous] // Allow employees to view their own profiles
        public async Task<IActionResult> Profile(int id)
        {
            if (User.IsInRole("Employee") && !User.IsInRole("Admin"))
            {
                var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);
                if (currentUser == null || currentUser.EmployeeId != id)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
            }

            var emp = await _employeeRepo.GetByIdAsync(id);
            if (emp == null) return NotFound();

            return View(emp);
        }

        [HttpGet]
        public async Task<IActionResult> GetCreateOrEditModal(int? id)
        {
            Employee emp = new Employee();
            if (id.HasValue && id.Value > 0)
            {
                var existing = await _employeeRepo.GetByIdAsync(id.Value);
                if (existing != null) emp = existing;
            }

            ViewBag.Departments = await _departmentRepo.GetAllAsync();
            return PartialView("_CreateEditModal", emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Employee model, IFormFile? profilePicFile)
        {
            if (ModelState.IsValid)
            {
                // Handle Profile Photo Uploads
                if (profilePicFile != null && profilePicFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(profilePicFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await profilePicFile.CopyToAsync(fileStream);
                    }

                    // Delete the old profile picture if updating
                    if (model.Id > 0 && !string.IsNullOrEmpty(model.ProfilePic))
                    {
                        var oldPath = Path.Combine(uploadsFolder, model.ProfilePic);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    model.ProfilePic = uniqueFileName;
                }
                else if (model.Id > 0)
                {
                    // Retain old profile picture value
                    var existing = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == model.Id);
                    if (existing != null)
                    {
                        model.ProfilePic = existing.ProfilePic;
                        model.UserId = existing.UserId;
                    }
                }

                if (model.Id == 0)
                {
                    await _employeeRepo.AddAsync(model);
                }
                else
                {
                    await _employeeRepo.UpdateAsync(model);
                }

                return Json(new { success = true, message = "Employee record saved successfully!" });
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return Json(new { success = false, message = string.Join(" ", errors) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _employeeRepo.GetByIdAsync(id);
            if (emp == null) return Json(new { success = false, message = "Employee not found." });

            await _employeeRepo.SoftDeleteAsync(id);
            return Json(new { success = true, message = "Employee deleted successfully (soft-delete)!" });
        }

        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            var employees = await _employeeRepo.GetAllActiveAsync();
            var bytes = _excelExportService.ExportEmployeesToExcel(employees);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Employees.xlsx");
        }
    }
}
