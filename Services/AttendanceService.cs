using EmployeeManagement.Models;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly ILeaveRequestRepository _leaveRepo;

        public AttendanceService(
            IAttendanceRepository attendanceRepo, 
            IEmployeeRepository employeeRepo,
            ILeaveRequestRepository leaveRepo)
        {
            _attendanceRepo = attendanceRepo;
            _employeeRepo = employeeRepo;
            _leaveRepo = leaveRepo;
        }

        public async Task<Attendance> CheckInAsync(int employeeId)
        {
            var today = DateTime.Today;
            var existing = await _attendanceRepo.GetByEmployeeIdAndDateAsync(employeeId, today);
            if (existing != null)
            {
                throw new InvalidOperationException("Already checked in today.");
            }

            var now = DateTime.Now;
            // Rule: Check-in after 12:00 PM counts as HalfDay
            string status = now.Hour >= 12 ? "HalfDay" : "Present";

            var attendance = new Attendance
            {
                EmployeeId = employeeId,
                Date = today,
                CheckIn = now,
                Status = status
            };

            await _attendanceRepo.AddAsync(attendance);
            return attendance;
        }

        public async Task<Attendance> CheckOutAsync(int employeeId)
        {
            var today = DateTime.Today;
            var existing = await _attendanceRepo.GetByEmployeeIdAndDateAsync(employeeId, today);
            if (existing == null)
            {
                throw new InvalidOperationException("No check-in record found for today.");
            }
            if (existing.CheckOut != null)
            {
                throw new InvalidOperationException("Already checked out today.");
            }

            existing.CheckOut = DateTime.Now;
            await _attendanceRepo.UpdateAsync(existing);
            return existing;
        }

        public async Task<Attendance?> GetTodayAttendanceAsync(int employeeId)
        {
            return await _attendanceRepo.GetByEmployeeIdAndDateAsync(employeeId, DateTime.Today);
        }

        public async Task AutoMarkAbsentsAsync()
        {
            var today = DateTime.Today;
            var activeEmployees = await _employeeRepo.GetAllActiveAsync();

            foreach (var emp in activeEmployees)
            {
                var attendance = await _attendanceRepo.GetByEmployeeIdAndDateAsync(emp.Id, today);
                if (attendance == null)
                {
                    // Check if employee is on approved leave today
                    var leaves = await _leaveRepo.GetApprovedInYearAsync(emp.Id, today.Year);
                    var isOnLeave = leaves.Any(l => today >= l.StartDate.Date && today <= l.EndDate.Date);

                    var newAttendance = new Attendance
                    {
                        EmployeeId = emp.Id,
                        Date = today,
                        Status = isOnLeave ? "Leave" : "Absent"
                    };

                    await _attendanceRepo.AddAsync(newAttendance);
                }
            }
        }
    }
}
