using ClosedXML.Excel;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public class ExcelExportService : IExcelExportService
    {
        public byte[] ExportEmployeesToExcel(IEnumerable<Employee> employees)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Employees");

                // Headers
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "First Name";
                worksheet.Cell(1, 3).Value = "Last Name";
                worksheet.Cell(1, 4).Value = "Email";
                worksheet.Cell(1, 5).Value = "Phone";
                worksheet.Cell(1, 6).Value = "Designation";
                worksheet.Cell(1, 7).Value = "Department";
                worksheet.Cell(1, 8).Value = "Salary";
                worksheet.Cell(1, 9).Value = "Hire Date";
                worksheet.Cell(1, 10).Value = "City";
                worksheet.Cell(1, 11).Value = "Status";

                // Format Header
                var headerRange = worksheet.Range("A1:K1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#3B82F6"); // Accent blue
                headerRange.Style.Font.FontColor = XLColor.White;

                int row = 2;
                foreach (var emp in employees)
                {
                    worksheet.Cell(row, 1).Value = $"EMS-{emp.Id:D4}";
                    worksheet.Cell(row, 2).Value = emp.FirstName;
                    worksheet.Cell(row, 3).Value = emp.LastName;
                    worksheet.Cell(row, 4).Value = emp.Email;
                    worksheet.Cell(row, 5).Value = emp.Phone;
                    worksheet.Cell(row, 6).Value = emp.Designation;
                    worksheet.Cell(row, 7).Value = emp.Department?.Name ?? "Unassigned";
                    worksheet.Cell(row, 8).Value = emp.Salary;
                    worksheet.Cell(row, 8).Style.NumberFormat.Format = "$#,##0.00";
                    worksheet.Cell(row, 9).Value = emp.HireDate.ToString("yyyy-MM-dd");
                    worksheet.Cell(row, 10).Value = emp.City;
                    worksheet.Cell(row, 11).Value = emp.IsActive ? "Active" : "Inactive";
                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}
