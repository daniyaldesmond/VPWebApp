using EmployeeManagement.Models;

namespace EmployeeManagement.Repositories
{
    public interface IPayrollRepository
    {
        Task<IEnumerable<Payroll>> GetAllAsync();
        Task<Payroll?> GetByIdAsync(int id);
        Task<IEnumerable<Payroll>> GetByEmployeeIdAsync(int employeeId);
        Task<Payroll?> GetByEmployeeAndMonthYearAsync(int employeeId, int month, int year);
        Task AddAsync(Payroll payroll);
        Task UpdateAsync(Payroll payroll);
    }
}
