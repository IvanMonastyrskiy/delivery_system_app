using DeliverySystemApp.Models;
using Microsoft.EntityFrameworkCore;
using DeliverySystemApp.Data;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace DeliverySystemApp.Services
{
    public class WarehouseLogService
    {
        private readonly AppDbContext _context;

        public WarehouseLogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(WarehouseLog log)
        {
            _context.WarehouseLogs.Add(log);
            await _context.SaveChangesAsync();
        }
        public async Task<List<WarehouseLog>> GetLogsAsync(
            DateTime? from = null,
            DateTime? to = null,
            int? warehouseId = null,
            string? action = null)
        {
            var query = _context.WarehouseLogs.AsQueryable();

            if (from.HasValue)
                query = query.Where(l => l.Timestamp >= from.Value.ToUniversalTime());

            if (to.HasValue)
                query = query.Where(l => l.Timestamp <= to.Value.ToUniversalTime());

            if (warehouseId.HasValue)
                query = query.Where(l => l.WarehouseId == warehouseId.Value);

            if (!string.IsNullOrEmpty(action))
                query = query.Where(l => l.Action == action);

            return await query
                .OrderByDescending(l => l.Timestamp)
                .Take(500)
                .ToListAsync();
        }
    }
}