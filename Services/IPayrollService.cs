using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IPayrollService
    {
        Task<Payroll> GenerateMonthlyPayrollAsync(int employeeId, int month, int year, decimal allowances, decimal deductions);
        byte[] GeneratePayslipPdf(Payroll payroll);
    }
}
