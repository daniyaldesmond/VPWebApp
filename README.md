# Employee Management System (EMS)

A complete, corporate Employee Management System built using **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core Code-First with SQLite**, **Bootstrap 5**, **ASP.NET Core Identity** (Role-Based Access Control), **DataTables**, **Chart.js**, **ClosedXML**, and **QuestPDF**.

---

## Technical Stack & Libraries
1. **Backend**: ASP.NET Core MVC (.NET 8)
2. **Database**: SQLite (via Entity Framework Core Code-First)
3. **Security**: ASP.NET Core Identity with 3 corporate roles (`Admin`, `HR`, `Employee`)
4. **CSS Styling**: Vanilla CSS and Bootstrap 5 with a custom dark-glassmorphism sidebar layout
5. **Charts**: Chart.js for data visualizations (doughnut allocation, line attendance trend)
6. **Data Exports**:
   - Excel exports of directory logs (via `ClosedXML`)
   - High-quality PDF payslip downloads (via `QuestPDF` Community License)
7. **Interactive Elements**: DataTables.net for client-side search/paging/filters, SweetAlert2 for action modals, and Toastr.js for notifications.

---

## Seed Accounts
At startup, the database is automatically created and seeded with 1 Admin account, 3 Departments, and 10 Employee profiles. Use these pre-configured logins to test different corporate views:

| Role | Username (Email) | Password | Full Name | Department / Title |
| :--- | :--- | :--- | :--- | :--- |
| **Admin** | `admin@ems.com` | `Admin@123` | System Admin | Technology / System Administrator |
| **HR** | `jane.smith@ems.com` | `Hr@123` | Jane Smith | Human Resources / HR Manager |
| **Employee** | `emily.d@ems.com` | `Employee@123` | Emily Davis | Technology / Software Developer |
| **Employee** | `neo@ems.com` | `Neo@123` | Thomas Anderson | Technology / System Architect |

---

## Project Structure
```text
C:\Projects\EmployeeManagement\
├── Controllers/              # MVC Routing & Action handling
│   ├── AccountController.cs       # Custom login, logout, and registration
│   ├── DashboardController.cs     # Multi-role corporate aggregates and chart feeds
│   ├── DepartmentController.cs    # Department CRUD and re-assignment constraints
│   ├── EmployeeController.cs      # Employee CRUD, file uploads, and Excel outputs
│   ├── AttendanceController.cs    # Punch in/out logs, reports, and calendar views
│   ├── LeaveController.cs         # Allowances tracking and approvals triggers
│   └── PayrollController.cs       # Generating payslips, releasing funds, PDF prints
├── Data/                     # EF Core DbContext and db seed initializers
│   ├── AppDbContext.cs
│   └── DbInitializer.cs
├── Models/                   # Data tables and form ViewModels
│   ├── ApplicationUser.cs
│   ├── Department.cs
│   ├── Employee.cs
│   ├── Attendance.cs
│   ├── LeaveRequest.cs
│   ├── Payroll.cs
│   ├── AccountViewModels.cs
│   └── DashboardViewModels.cs
├── Repositories/             # Query abstraction layer
│   ├── EmployeeRepository.cs
│   ├── DepartmentRepository.cs
│   ├── AttendanceRepository.cs
│   ├── LeaveRequestRepository.cs
│   └── PayrollRepository.cs
├── Services/                 # Core business logic handlers & Background jobs
│   ├── LeaveService.cs            # Dynamic annual balance calculations
│   ├── PayrollService.cs          # QuestPDF payslip compilation
│   ├── AttendanceService.cs       # Clock actions and absent marking routines
│   ├── ExcelExportService.cs      # ClosedXML spreadsheet exporter
│   └── AutoAbsentBackgroundService.cs # Daily hosted background check job
├── Views/                    # HTML Razor layout pages and AJAX forms
└── wwwroot/                  # Profile picture uploads and asset sheets
```

---

## Run and Build Instructions

Follow these commands in the terminal inside `C:\Projects\EmployeeManagement` to run the application:

1. **Restore dependencies**:
   ```powershell
   & "C:\Program Files\dotnet\dotnet.exe" restore
   ```

2. **Build the application**:
   ```powershell
   & "C:\Program Files\dotnet\dotnet.exe" build
   ```

3. **Start the web server**:
   ```powershell
   & "C:\Program Files\dotnet\dotnet.exe" run
   ```

Once running, navigate to `http://localhost:5000` or `https://localhost:5001` in your browser. The application will trigger `EnsureCreated` on start, creating `EmployeeManagement.db` locally and seeding all directories automatically.

---

## Core Features
1. **Interactive Check-In Station**: Employee home panels feature live clocks. Employees can check-in and check-out instantly. Punch-ins after 12:00 PM are auto-flagged as HalfDay.
2. **Auto-Absent Background Job**: A background hosted worker checks for active employees at 11:55 PM daily, automatically marking un-flagged accounts as Absent or on Leave.
3. **Approval-Attendance Sync**: Approved leave applications automatically populate the attendance history sheet for those dates.
4. **Dynamic Leave Balance Check**: Submitting a leave request checks the employee's approved leave history for the current year. It checks against allowance limits (Sick: 10, Casual: 15, Annual: 20 days) and restricts submission if allowances are exhausted.
5. **Interactive AJAX Modals**: Create, edit, and adjust settings for employees, departments, and payroll variables inside modern Bootstrap glass modals.
