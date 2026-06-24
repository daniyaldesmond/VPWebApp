using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRequestRepository _leaveRepo;

        public LeaveService(ILeaveRequestRepository leaveRepo)
        {
            _leaveRepo = leaveRepo;
        }

        public async Task<IEnumerable<LeaveBalance>> GetLeaveBalancesAsync(int employeeId, int year)
        {
            var approvedRequests = await _leaveRepo.GetApprovedInYearAsync(employeeId, year);

            int sickUsed = 0;
            int casualUsed = 0;
            int annualUsed = 0;

            foreach (var req in approvedRequests)
            {
                // Calculate overlapping days in the given year
                var start = req.StartDate < new DateTime(year, 1, 1) ? new DateTime(year, 1, 1) : req.StartDate;
                var end = req.EndDate > new DateTime(year, 12, 31) ? new DateTime(year, 12, 31) : req.EndDate;

                int days = (end.Date - start.Date).Days + 1;
                if (days < 0) days = 0;

                if (req.Type.Equals("Sick", StringComparison.OrdinalIgnoreCase))
                    sickUsed += days;
                else if (req.Type.Equals("Casual", StringComparison.OrdinalIgnoreCase))
                    casualUsed += days;
                else if (req.Type.Equals("Annual", StringComparison.OrdinalIgnoreCase))
                    annualUsed += days;
            }

            return new List<LeaveBalance>
            {
                new LeaveBalance { Type = "Sick", Limit = 10, Used = sickUsed },
                new LeaveBalance { Type = "Casual", Limit = 15, Used = casualUsed },
                new LeaveBalance { Type = "Annual", Limit = 20, Used = annualUsed }
            };
        }

        public async Task<bool> HasEnoughBalanceAsync(int employeeId, string type, DateTime start, DateTime end)
        {
            int requestedDays = (end.Date - start.Date).Days + 1;
            if (requestedDays <= 0) return false;

            int year = start.Year;
            var balances = await GetLeaveBalancesAsync(employeeId, year);
            var balance = balances.FirstOrDefault(b => b.Type.Equals(type, StringComparison.OrdinalIgnoreCase));

            if (balance == null) return false;
            return requestedDays <= balance.Remaining;
        }
    }
}
