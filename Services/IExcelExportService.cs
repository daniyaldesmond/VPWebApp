using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IExcelExportService
    {
        byte[] ExportEmployeesToExcel(IEnumerable<Employee> employees);
    }
}
