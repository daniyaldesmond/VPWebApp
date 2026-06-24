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
    public class LeaveController : Controller
    {
        private readonly ILeaveRequestRepository _leaveRepo;
        private readonly ILeaveService _leaveService;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public LeaveController(
            ILeaveRequestRepository leaveRepo,
            ILeaveService leaveService,
            IEmployeeRepository employeeRepo,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _leaveRepo = leaveRepo;
            _leaveService = leaveService;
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
                var requests = await _leaveRepo.GetAllAsync();
                return View("IndexAdmin", requests);
            }
            else
            {
                if (!user.EmployeeId.HasValue) return RedirectToAction("AccessDenied", "Account");
                var requests = await _leaveRepo.GetByEmployeeIdAsync(user.EmployeeId.Value);
                return View("IndexEmployee", requests);
            }
        }

        public async Task<IActionResult> Balances()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.EmployeeId.HasValue) return RedirectToAction("AccessDenied", "Account");

            var balances = await _leaveService.GetLeaveBalancesAsync(user.EmployeeId.Value, DateTime.Today.Year);
            var history = await _leaveRepo.GetByEmployeeIdAsync(user.EmployeeId.Value);
            
            ViewBag.Balances = balances;
            return View(history);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(string type, DateTime startDate, DateTime endDate, string reason)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null || !user.EmployeeId.HasValue)
                {
                    return Json(new { success = false, message = "Employee profile not found." });
                }

                if (endDate.Date < startDate.Date)
                {
                    return Json(new { success = false, message = "End Date cannot be earlier than Start Date." });
                }

                var eligible = await _leaveService.HasEnoughBalanceAsync(user.EmployeeId.Value, type, startDate, endDate);
                if (!eligible)
                {
                    return Json(new { success = false, message = $"Insufficient leave balance. You do not have enough remaining {type} leave days." });
                }

                var request = new LeaveRequest
                {
                    EmployeeId = user.EmployeeId.Value,
                    Type = type,
                    StartDate = startDate,
                    EndDate = endDate,
                    Reason = reason,
                    Status = "Pending"
                };

                await _leaveRepo.AddAsync(request);
                return Json(new { success = true, message = "Leave request submitted successfully for approval." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.EmployeeId.HasValue)
            {
                return Json(new { success = false, message = "Authorized profile not found." });
            }

            var request = await _leaveRepo.GetByIdAsync(id);
            if (request == null) return Json(new { success = false, message = "Leave request not found." });

            if (request.Status != "Pending")
            {
                return Json(new { success = false, message = "Request has already been processed." });
            }

            request.Status = "Approved";
            request.ApprovedById = user.EmployeeId.Value;
            await _leaveRepo.UpdateAsync(request);

            // Sync with attendance table
            var today = DateTime.Today;
            for (var date = request.StartDate.Date; date <= request.EndDate.Date; date = date.AddDays(1))
            {
                if (date <= today)
                {
                    var existingAtt = await _context.Attendances.FirstOrDefaultAsync(a => a.EmployeeId == request.EmployeeId && a.Date == date);
                    if (existingAtt != null)
                    {
                        existingAtt.Status = "Leave";
                        _context.Attendances.Update(existingAtt);
                    }
                    else
                    {
                        var newAtt = new Attendance
                        {
                            EmployeeId = request.EmployeeId,
                            Date = date,
                            Status = "Leave"
                        };
                        await _context.Attendances.AddAsync(newAtt);
                    }
                }
            }
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Leave request approved successfully!" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.EmployeeId.HasValue)
            {
                return Json(new { success = false, message = "Authorized profile not found." });
            }

            var request = await _leaveRepo.GetByIdAsync(id);
            if (request == null) return Json(new { success = false, message = "Leave request not found." });

            if (request.Status != "Pending")
            {
                return Json(new { success = false, message = "Request has already been processed." });
            }

            request.Status = "Rejected";
            request.ApprovedById = user.EmployeeId.Value;
            await _leaveRepo.UpdateAsync(request);

            return Json(new { success = true, message = "Leave request rejected successfully!" });
        }
    }
}
