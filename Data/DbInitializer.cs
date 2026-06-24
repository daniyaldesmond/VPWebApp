using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Models;

namespace EmployeeManagement.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Seed Roles
            var roles = new[] { "Admin", "Employee" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed Departments (if none exist)
            if (!await context.Departments.AnyAsync())
            {
                var tech = new Department { Name = "Technology", Description = "IT Infrastructure and Software Development" };
                var hr = new Department { Name = "Human Resources", Description = "Talent Acquisition, Welfare and Operations" };
                var finance = new Department { Name = "Finance", Description = "Accounts, Payroll, Audit and Tax" };

                context.Departments.AddRange(tech, hr, finance);
                await context.SaveChangesAsync();

                // Seed 10 Employees with Pakistani names
                var employees = new List<Employee>
                {
                    new Employee
                    {
                        FirstName = "Kamran", LastName = "Abbasi", Email = "kamran.abbasi@ems.com", Phone = "1234567890",
                        DOB = new DateTime(1985, 5, 15), HireDate = new DateTime(2020, 1, 1), Salary = 120000,
                        DepartmentId = tech.Id, Designation = "System Administrator", Address = "123 Korangi Road", City = "Karachi"
                    },
                    new Employee
                    {
                        FirstName = "Zain", LastName = "Malik", Email = "zain.malik@ems.com", Phone = "1234567891",
                        DOB = new DateTime(1990, 8, 20), HireDate = new DateTime(2021, 3, 10), Salary = 95000,
                        DepartmentId = tech.Id, Designation = "Technology Manager", Address = "456 DHA Phase 5", City = "Lahore"
                    },
                    new Employee
                    {
                        FirstName = "Sana", LastName = "Ahmed", Email = "sana.ahmed@ems.com", Phone = "1234567892",
                        DOB = new DateTime(1988, 12, 5), HireDate = new DateTime(2021, 6, 1), Salary = 85000,
                        DepartmentId = hr.Id, Designation = "HR Manager", Address = "789 F-7 Markaz", City = "Islamabad"
                    },
                    new Employee
                    {
                        FirstName = "Bilal", LastName = "Siddiqui", Email = "bilal.s@ems.com", Phone = "1234567893",
                        DOB = new DateTime(1987, 4, 25), HireDate = new DateTime(2022, 1, 15), Salary = 90000,
                        DepartmentId = finance.Id, Designation = "Finance Manager", Address = "321 Gulberg 3", City = "Lahore"
                    },
                    new Employee
                    {
                        FirstName = "Ayesha", LastName = "Khan", Email = "ayesha.k@ems.com", Phone = "1234567894",
                        DOB = new DateTime(1993, 2, 10), HireDate = new DateTime(2022, 5, 20), Salary = 75000,
                        DepartmentId = tech.Id, Designation = "Software Developer", Address = "555 Saddar", City = "Rawalpindi"
                    },
                    new Employee
                    {
                        FirstName = "Hamza", LastName = "Yusuf", Email = "hamza.y@ems.com", Phone = "1234567895",
                        DOB = new DateTime(1991, 10, 30), HireDate = new DateTime(2022, 9, 1), Salary = 70000,
                        DepartmentId = tech.Id, Designation = "QA Engineer", Address = "777 Clifton Block 2", City = "Karachi"
                    },
                    new Employee
                    {
                        FirstName = "Faisal", LastName = "Iqbal", Email = "faisal.i@ems.com", Phone = "1234567896",
                        DOB = new DateTime(1994, 7, 12), HireDate = new DateTime(2023, 1, 10), Salary = 60000,
                        DepartmentId = hr.Id, Designation = "HR Recruiter", Address = "888 Samanabad", City = "Faisalabad"
                    },
                    new Employee
                    {
                        FirstName = "Tariq", LastName = "Mahmood", Email = "tariq.m@ems.com", Phone = "1234567897",
                        DOB = new DateTime(1989, 3, 18), HireDate = new DateTime(2023, 2, 15), Salary = 65000,
                        DepartmentId = finance.Id, Designation = "Finance Analyst", Address = "999 Cantt Area", City = "Multan"
                    },
                    new Employee
                    {
                        FirstName = "Saad", LastName = "Rehman", Email = "saad.r@ems.com", Phone = "1234567898",
                        DOB = new DateTime(1992, 11, 22), HireDate = new DateTime(2023, 6, 1), Salary = 78000,
                        DepartmentId = tech.Id, Designation = "DevOps Engineer", Address = "111 G-11 Markaz", City = "Islamabad"
                    },
                    new Employee
                    {
                        FirstName = "Arsalan", LastName = "Shah", Email = "arsalan.s@ems.com", Phone = "1234567899",
                        DOB = new DateTime(1990, 9, 2), HireDate = new DateTime(2019, 9, 9), Salary = 110000,
                        DepartmentId = tech.Id, Designation = "System Architect", Address = "101 Model Town", City = "Lahore"
                    }
                };

                context.Employees.AddRange(employees);
                await context.SaveChangesAsync();

                // Assign Department Managers
                tech.ManagerId = employees.First(e => e.LastName == "Malik").Id;
                hr.ManagerId = employees.First(e => e.LastName == "Ahmed").Id;
                finance.ManagerId = employees.First(e => e.LastName == "Siddiqui").Id;
                await context.SaveChangesAsync();

                // Create Application Users linked to Employees
                // Admin Account
                var adminEmp = employees.First(e => e.LastName == "Abbasi");
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmp.Email,
                    Email = adminEmp.Email,
                    FullName = adminEmp.FullName,
                    EmployeeId = adminEmp.Id,
                    EmailConfirmed = true
                };
                if (await userManager.CreateAsync(adminUser, "Admin@123") == IdentityResult.Success)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    adminEmp.UserId = adminUser.Id;
                }

                // HR Account
                var hrEmp = employees.First(e => e.LastName == "Ahmed");
                var hrUser = new ApplicationUser
                {
                    UserName = hrEmp.Email,
                    Email = hrEmp.Email,
                    FullName = hrEmp.FullName,
                    EmployeeId = hrEmp.Id,
                    EmailConfirmed = true
                };
                if (await userManager.CreateAsync(hrUser, "Hr@123") == IdentityResult.Success)
                {
                    await userManager.AddToRoleAsync(hrUser, "Employee");
                    hrEmp.UserId = hrUser.Id;
                }

                // Employee Account 1 (Ayesha)
                var devEmp = employees.First(e => e.LastName == "Khan");
                var devUser = new ApplicationUser
                {
                    UserName = devEmp.Email,
                    Email = devEmp.Email,
                    FullName = devEmp.FullName,
                    EmployeeId = devEmp.Id,
                    EmailConfirmed = true
                };
                if (await userManager.CreateAsync(devUser, "Employee@123") == IdentityResult.Success)
                {
                    await userManager.AddToRoleAsync(devUser, "Employee");
                    devEmp.UserId = devUser.Id;
                }

                // Employee Account 2 (Arsalan)
                var neoEmp = employees.First(e => e.LastName == "Shah");
                var neoUser = new ApplicationUser
                {
                    UserName = neoEmp.Email,
                    Email = neoEmp.Email,
                    FullName = neoEmp.FullName,
                    EmployeeId = neoEmp.Id,
                    EmailConfirmed = true
                };
                if (await userManager.CreateAsync(neoUser, "Neo@123") == IdentityResult.Success)
                {
                    await userManager.AddToRoleAsync(neoUser, "Employee");
                    neoEmp.UserId = neoUser.Id;
                }

                await context.SaveChangesAsync();

                // Seed some mock attendance, leaves, and payroll records to make dashboard live initially
                var today = DateTime.Today;
                
                // Attendance: Zain, Sana, Bilal, Ayesha, Hamza, Faisal present today
                var presentEmployees = new[] { "Malik", "Ahmed", "Siddiqui", "Khan", "Yusuf", "Iqbal" };
                foreach (var empLastName in presentEmployees)
                {
                    var emp = employees.First(e => e.LastName == empLastName);
                    context.Attendances.Add(new Attendance
                    {
                        EmployeeId = emp.Id,
                        Date = today,
                        CheckIn = today.AddHours(9).AddMinutes(new Random().Next(0, 30)),
                        CheckOut = today.AddHours(17).AddMinutes(new Random().Next(0, 30)),
                        Status = "Present"
                    });
                }

                // Seed some recent historical attendance for the trend chart (last 7 days)
                for (int i = 1; i <= 7; i++)
                {
                    var date = today.AddDays(-i);
                    // Skip Sunday
                    if (date.DayOfWeek == DayOfWeek.Sunday) continue;

                    foreach (var emp in employees.Take(7))
                    {
                        // 80% chance of present, 10% leave, 10% absent
                        var roll = new Random().Next(0, 10);
                        var status = roll < 8 ? "Present" : (roll == 8 ? "Leave" : "Absent");

                        context.Attendances.Add(new Attendance
                        {
                            EmployeeId = emp.Id,
                            Date = date,
                            CheckIn = status == "Present" ? date.AddHours(9) : (DateTime?)null,
                            CheckOut = status == "Present" ? date.AddHours(17) : (DateTime?)null,
                            Status = status
                        });
                    }
                }

                // LeaveRequest: Ayesha Khan has a pending Sick leave
                context.LeaveRequests.Add(new LeaveRequest
                {
                    EmployeeId = devEmp.Id,
                    Type = "Sick",
                    StartDate = today.AddDays(2),
                    EndDate = today.AddDays(3),
                    Reason = "Medical checkup and rest",
                    Status = "Pending"
                });

                // LeaveRequest: Arsalan has an approved Annual leave last week
                context.LeaveRequests.Add(new LeaveRequest
                {
                    EmployeeId = neoEmp.Id,
                    Type = "Annual",
                    StartDate = today.AddDays(-10),
                    EndDate = today.AddDays(-8),
                    Reason = "Family vacation",
                    Status = "Approved",
                    ApprovedById = adminEmp.Id
                });

                // Payroll: Seed payroll records for last month
                var lastMonth = today.AddMonths(-1);
                foreach (var emp in employees.Take(5))
                {
                    var basic = emp.Salary / 12;
                    var allowances = basic * 0.1m;
                    var deductions = basic * 0.05m;
                    context.Payrolls.Add(new Payroll
                    {
                        EmployeeId = emp.Id,
                        Month = lastMonth.Month,
                        Year = lastMonth.Year,
                        BasicSalary = basic,
                        Allowances = allowances,
                        Deductions = deductions,
                        NetSalary = basic + allowances - deductions,
                        PaymentDate = lastMonth.AddDays(5),
                        Status = "Paid"
                    });
                }

                await context.SaveChangesAsync();
            }
        }
    }
}
