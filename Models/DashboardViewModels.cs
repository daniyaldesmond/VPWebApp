using EmployeeManagement.Services;

namespace EmployeeManagement.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalEmployees { get; set; }
        public int PresentToday { get; set; }
        public int PendingLeaves { get; set; }
        public IEnumerable<LeaveRequest> RecentLeaves { get; set; } = new List<LeaveRequest>();
    }

    public class EmployeeDashboardViewModel
    {
        public Employee Employee { get; set; } = null!;
        public Attendance? TodayAttendance { get; set; }
        public IEnumerable<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
        public IEnumerable<LeaveRequest> MyRecentLeaves { get; set; } = new List<LeaveRequest>();
        public IEnumerable<Payroll> MyRecentPayrolls { get; set; } = new List<Payroll>();
    }
}
