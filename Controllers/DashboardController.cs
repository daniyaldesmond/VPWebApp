using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using EmployeeManagement.Repositories;
using EmployeeManagement.Services;

namespace EmployeeManagement.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IDepartmentRepository _departmentRepo;
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly ILeaveRequestRepository _leaveRepo;
        private readonly ILeaveService _leaveService;
        private readonly IPayrollRepository _payrollRepo;

        public DashboardController(
            UserManager<ApplicationUser> userManager,
            IEmployeeRepository employeeRepo,
            IDepartmentRepository departmentRepo,
            IAttendanceRepository attendanceRepo,
            ILeaveRequestRepository leaveRepo,
            ILeaveService leaveService,
            IPayrollRepository payrollRepo)
        {
            _userManager = userManager;
            _employeeRepo = employeeRepo;
            _departmentRepo = departmentRepo;
            _attendanceRepo = attendanceRepo;
            _leaveRepo = leaveRepo;
            _leaveService = leaveService;
            _payrollRepo = payrollRepo;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            if (User.IsInRole("Admin"))
            {
                var employees = await _employeeRepo.GetAllActiveAsync();
                var today = DateTime.Today;
                var todayAttendance = await _attendanceRepo.GetByDateAsync(today);
                var pendingLeaves = await _leaveRepo.GetPendingAsync();
                var allLeaves = await _leaveRepo.GetAllAsync();

                var vm = new AdminDashboardViewModel
                {
                    TotalEmployees = employees.Count(),
                    PresentToday = todayAttendance.Count(a => a.Status == "Present" || a.Status == "HalfDay"),
                    PendingLeaves = pendingLeaves.Count(),
                    RecentLeaves = allLeaves.Take(5)
                };
                return View("AdminIndex", vm);
            }
            else
            {
                if (!user.EmployeeId.HasValue)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }

                var emp = await _employeeRepo.GetByIdAsync(user.EmployeeId.Value);
                if (emp == null) return RedirectToAction("AccessDenied", "Account");

                var todayAttendance = await _attendanceRepo.GetByEmployeeIdAndDateAsync(emp.Id, DateTime.Today);
                var balances = await _leaveService.GetLeaveBalancesAsync(emp.Id, DateTime.Today.Year);
                var myLeaves = await _leaveRepo.GetByEmployeeIdAsync(emp.Id);
                var myPayrolls = await _payrollRepo.GetByEmployeeIdAsync(emp.Id);

                var vm = new EmployeeDashboardViewModel
                {
                    Employee = emp,
                    TodayAttendance = todayAttendance,
                    LeaveBalances = balances,
                    MyRecentLeaves = myLeaves.Take(5),
                    MyRecentPayrolls = myPayrolls.Take(5)
                };
                return View("EmployeeIndex", vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartmentChartData()
        {
            var departments = await _departmentRepo.GetAllAsync();
            var data = departments.Select(d => new
            {
                departmentName = d.Name,
                count = d.Employees.Count(e => e.IsActive)
            });
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAttendanceTrendData()
        {
            var today = DateTime.Today;
            var trend = new List<object>();

            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                var dayAttendance = await _attendanceRepo.GetByDateAsync(date);
                var count = dayAttendance.Count(a => a.Status == "Present" || a.Status == "HalfDay");
                
                trend.Add(new
                {
                    date = date.ToString("ddd (MM/dd)"),
                    count = count
                });
            }

            return Json(trend);
        }
    }
}
