using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IAttendanceService
    {
        Task<Attendance> CheckInAsync(int employeeId);
        Task<Attendance> CheckOutAsync(int employeeId);
        Task<Attendance?> GetTodayAttendanceAsync(int employeeId);
        Task AutoMarkAbsentsAsync();
    }
}
