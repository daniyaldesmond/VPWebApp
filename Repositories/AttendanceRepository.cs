using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Data;
using EmployeeManagement.Models;

namespace EmployeeManagement.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext _context;

        public AttendanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Attendance>> GetAllAsync()
        {
            return await _context.Attendances
                .Include(a => a.Employee)
                .OrderByDescending(a => a.Date)
                .ToListAsync();
        }

        public async Task<Attendance?> GetByIdAsync(int id)
        {
            return await _context.Attendances
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Attendance?> GetByEmployeeIdAndDateAsync(int employeeId, DateTime date)
        {
            var dateOnly = date.Date;
            return await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == dateOnly);
        }

        public async Task<IEnumerable<Attendance>> GetByDateAsync(DateTime date)
        {
            var dateOnly = date.Date;
            return await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date == dateOnly)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attendance>> GetEmployeeHistoryAsync(int employeeId, int month, int year)
        {
            return await _context.Attendances
                .Where(a => a.EmployeeId == employeeId && a.Date.Month == month && a.Date.Year == year)
                .OrderBy(a => a.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attendance>> GetDateRangeReportAsync(DateTime start, DateTime end)
        {
            return await _context.Attendances
                .Include(a => a.Employee)
                .ThenInclude(e => e!.Department)
                .Where(a => a.Date >= start.Date && a.Date <= end.Date)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.Employee!.LastName)
                .ToListAsync();
        }

        public async Task AddAsync(Attendance attendance)
        {
            attendance.Date = attendance.Date.Date;
            await _context.Attendances.AddAsync(attendance);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Attendance attendance)
        {
            _context.Attendances.Update(attendance);
            await _context.SaveChangesAsync();
        }
    }
}
