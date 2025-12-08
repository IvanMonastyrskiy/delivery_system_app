using DeliverySystemApp.Data;
using DeliverySystemApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystemApp.Services
{
    public class EmployeeManagementService
    {
        private readonly AppDbContext _context;

        public EmployeeManagementService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees
                .Include(e => e.Position)
                .OrderBy(e => e.EmployeeId)
                .ToListAsync();
        }
        public async Task<List<Position>> GetAllPositionsAsync()
        {
            return await _context.Positions
                .OrderBy(p => p.PositionId)
                .ToListAsync();
        }

        public async Task<bool> UpdateEmployeeRoleAsync(int employeeId, int newPositionId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null)
                return false;

            employee.PositionId = newPositionId;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
