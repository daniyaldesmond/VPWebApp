using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public class LeaveBalance
    {
        public string Type { get; set; } = string.Empty;
        public int Limit { get; set; }
        public int Used { get; set; }
        public int Remaining => Limit - Used;
    }

    public interface ILeaveService
    {
        Task<IEnumerable<LeaveBalance>> GetLeaveBalancesAsync(int employeeId, int year);
        Task<bool> HasEnoughBalanceAsync(int employeeId, string type, DateTime start, DateTime end);
    }
}
