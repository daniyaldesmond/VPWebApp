using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using EmployeeManagement.Models;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepository _payrollRepo;
        private readonly IEmployeeRepository _employeeRepo;

        public PayrollService(IPayrollRepository payrollRepo, IEmployeeRepository employeeRepo)
        {
            _payrollRepo = payrollRepo;
            _employeeRepo = employeeRepo;
            // Activate the Community License for QuestPDF
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<Payroll> GenerateMonthlyPayrollAsync(int employeeId, int month, int year, decimal allowances, decimal deductions)
        {
            var employee = await _employeeRepo.GetByIdAsync(employeeId);
            if (employee == null) throw new ArgumentException("Employee not found");

            var existing = await _payrollRepo.GetByEmployeeAndMonthYearAsync(employeeId, month, year);
            if (existing != null)
            {
                existing.BasicSalary = employee.Salary / 12;
                existing.Allowances = allowances;
                existing.Deductions = deductions;
                existing.NetSalary = existing.BasicSalary + allowances - deductions;
                await _payrollRepo.UpdateAsync(existing);
                return existing;
            }

            var basicSalary = employee.Salary / 12;
            var payroll = new Payroll
            {
                EmployeeId = employeeId,
                Month = month,
                Year = year,
                BasicSalary = basicSalary,
                Allowances = allowances,
                Deductions = deductions,
                NetSalary = basicSalary + allowances - deductions,
                Status = "Pending"
            };

            await _payrollRepo.AddAsync(payroll);
            return payroll;
        }

        public byte[] GeneratePayslipPdf(Payroll payroll)
        {
            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5.Landscape());
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Darken3));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(column =>
                        {
                            column.Item().Text("EMPLOYEE MANAGEMENT SYSTEM").FontSize(14).Bold().FontColor(Colors.Blue.Darken3);
                            column.Item().Text("123 Enterprise Way, Tech City").FontSize(8).Italic();
                        });

                        row.ConstantItem(100).AlignRight().Column(column =>
                        {
                            column.Item().Text("PAYSLIP").FontSize(16).Bold().FontColor(Colors.Grey.Darken2);
                            column.Item().Text($"Month: {payroll.Month:D2}/{payroll.Year}").FontSize(9);
                        });
                    });

                    page.Content().PaddingTop(1, Unit.Centimetre).Column(column =>
                    {
                        column.Spacing(8);
                        
                        // Employee Info Section
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Employee ID: EMS-{payroll.EmployeeId:D4}").Bold();
                                c.Item().Text($"Name: {payroll.Employee?.FullName}");
                                c.Item().Text($"Designation: {payroll.Employee?.Designation}");
                                c.Item().Text($"Department: {payroll.Employee?.Department?.Name ?? "Unassigned"}");
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Payment Status: {payroll.Status}").Bold().FontColor(payroll.Status == "Paid" ? Colors.Green.Darken2 : Colors.Orange.Darken2);
                                c.Item().Text($"Payment Date: {(payroll.PaymentDate.HasValue ? payroll.PaymentDate.Value.ToString("yyyy-MM-dd") : "N/A")}");
                            });
                        });

                        column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        // Salary Details Table
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.ConstantColumn(100);
                            });

                            // Header
                            table.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Description").Bold();
                            table.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Amount").Bold().AlignRight();

                            // Rows
                            table.Cell().Padding(4).Text("Basic Salary");
                            table.Cell().Padding(4).Text($"${payroll.BasicSalary:N2}").AlignRight();

                            table.Cell().Padding(4).Text("Allowances");
                            table.Cell().Padding(4).Text($"${payroll.Allowances:N2}").AlignRight();

                            table.Cell().Padding(4).Text("Deductions");
                            table.Cell().Padding(4).Text($"-${payroll.Deductions:N2}").AlignRight();
                        });

                        column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        // Net Salary Display
                        column.Item().AlignRight().Text(x =>
                        {
                            x.Span("Net Salary: ").Bold().FontSize(12);
                            x.Span($"${payroll.NetSalary:N2}").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("This is a computer-generated payslip and does not require a physical signature.").FontSize(7).Italic();
                    });
                });
            }).GeneratePdf();

            return pdfBytes;
        }
    }
}
