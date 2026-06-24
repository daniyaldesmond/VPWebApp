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
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public AttendanceController(
            IAttendanceService attendanceService,
            IAttendanceRepository attendanceRepo,
            IEmployeeRepository employeeRepo,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _attendanceService = attendanceService;
            _attendanceRepo = attendanceRepo;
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
                var today = DateTime.Today;
                var logs = await _attendanceRepo.GetByDateAsync(today);
                ViewBag.Employees = await _employeeRepo.GetAllActiveAsync();
                return View("IndexAdmin", logs);
            }
            else
            {
                if (!user.EmployeeId.HasValue) return RedirectToAction("AccessDenied", "Account");
                var todayAttendance = await _attendanceService.GetTodayAttendanceAsync(user.EmployeeId.Value);
                return View("IndexEmployee", todayAttendance);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CheckIn()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null || !user.EmployeeId.HasValue)
                {
                    return Json(new { success = false, message = "Employee account not linked." });
                }

                var attendance = await _attendanceService.CheckInAsync(user.EmployeeId.Value);
                return Json(new { success = true, message = $"Checked in successfully at {attendance.CheckIn:hh:mm tt} as {attendance.Status}!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CheckOut()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null || !user.EmployeeId.HasValue)
                {
                    return Json(new { success = false, message = "Employee account not linked." });
                }

                var attendance = await _attendanceService.CheckOutAsync(user.EmployeeId.Value);
                return Json(new { success = true, message = $"Checked out successfully at {attendance.CheckOut:hh:mm tt}!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> History(int? employeeId, int? month, int? year)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            int targetEmpId;
            if (employeeId.HasValue)
            {
                if (!User.IsInRole("Admin") && user.EmployeeId != employeeId.Value)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
                targetEmpId = employeeId.Value;
            }
            else
            {
                if (!user.EmployeeId.HasValue) return RedirectToAction("AccessDenied", "Account");
                targetEmpId = user.EmployeeId.Value;
            }

            var selectedMonth = month ?? DateTime.Today.Month;
            var selectedYear = year ?? DateTime.Today.Year;

            var emp = await _employeeRepo.GetByIdAsync(targetEmpId);
            if (emp == null) return NotFound();

            var history = await _attendanceRepo.GetEmployeeHistoryAsync(targetEmpId, selectedMonth, selectedYear);

            ViewBag.Employee = emp;
            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.SelectedYear = selectedYear;

            return View(history);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Report(DateTime? start, DateTime? end)
        {
            var startDate = start ?? DateTime.Today.AddDays(-30);
            var endDate = end ?? DateTime.Today;

            var reportLogs = await _attendanceRepo.GetDateRangeReportAsync(startDate, endDate);

            ViewBag.Start = startDate;
            ViewBag.End = endDate;

            return View(reportLogs);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetCreateOrEditModal(int? id)
        {
            Attendance att = new Attendance { Date = DateTime.Today };
            if (id.HasValue && id.Value > 0)
            {
                var existing = await _attendanceRepo.GetByIdAsync(id.Value);
                if (existing != null) att = existing;
            }

            ViewBag.Employees = await _employeeRepo.GetAllActiveAsync();
            return PartialView("_CreateEditModal", att);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Save(Attendance model, string? checkInTime, string? checkOutTime)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(checkInTime))
                {
                    model.CheckIn = model.Date.Date.Add(TimeSpan.Parse(checkInTime));
                }
                else
                {
                    model.CheckIn = null;
                }

                if (!string.IsNullOrEmpty(checkOutTime))
                {
                    model.CheckOut = model.Date.Date.Add(TimeSpan.Parse(checkOutTime));
                }
                else
                {
                    model.CheckOut = null;
                }

                if (model.Id == 0)
                {
                    await _attendanceRepo.AddAsync(model);
                }
                else
                {
                    await _attendanceRepo.UpdateAsync(model);
                }
                return Json(new { success = true, message = "Attendance record saved successfully!" });
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return Json(new { success = false, message = string.Join(" ", errors) });
        }
    }
}
