using EmployeeManagement.Models;

namespace EmployeeManagement.Repositories
{
    public interface IAttendanceRepository
    {
        Task<IEnumerable<Attendance>> GetAllAsync();
        Task<Attendance?> GetByIdAsync(int id);
        Task<Attendance?> GetByEmployeeIdAndDateAsync(int employeeId, DateTime date);
        Task<IEnumerable<Attendance>> GetByDateAsync(DateTime date);
        Task<IEnumerable<Attendance>> GetEmployeeHistoryAsync(int employeeId, int month, int year);
        Task<IEnumerable<Attendance>> GetDateRangeReportAsync(DateTime start, DateTime end);
        Task AddAsync(Attendance attendance);
        Task UpdateAsync(Attendance attendance);
    }
}
