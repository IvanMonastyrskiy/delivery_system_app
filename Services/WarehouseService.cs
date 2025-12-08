using DeliverySystemApp.Data;
using DeliverySystemApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystemApp.Services
{
    public class WarehouseService
    {
        private readonly AppDbContext _context;
        private readonly WarehouseLogService _logService;
        private readonly UserSessionService? _sessionService;

        public WarehouseService(AppDbContext context, WarehouseLogService logService, UserSessionService sessionService)
        {
            _context = context;
            _logService = logService;
            _sessionService = sessionService;
        }
        public async Task<Warehouse?> GetWarehouseByIdAsync(int warehouseId)
        {
            return await _context.Warehouses
                .Include(w => w.WarehouseProducts!)
                    .ThenInclude(wp => wp.Product!)
                        .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(w => w.WarehouseId == warehouseId);
        }
        public async Task<List<Warehouse>> GetWarehousesAsync()
        {
            return await _context.Warehouses
                .Include(w => w.WarehouseProducts)
                    .ThenInclude(wp => wp.Product)
                        .ThenInclude(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
        }
        private string? GetCurrentUserId()
            => _sessionService.CurrentUser?.EmployeeId.ToString();

        private string? GetCurrentUserName()
            => _sessionService.CurrentUser?.FirstName;

        public async Task AddProductToWarehouseAsync(int warehouseId, int productId, int quantity)
        {
            var warehouse = await _context.Warehouses
                .Include(w => w.WarehouseProducts)
                .FirstOrDefaultAsync(w => w.WarehouseId == warehouseId);

            var product = await _context.Products.FindAsync(productId);

            if (warehouse == null || product == null) return;

            var wp = warehouse.WarehouseProducts?.FirstOrDefault(x => x.ProductId == productId);
            if (wp == null)
            {
                wp = new WarehouseProduct { ProductId = productId, Quantity = 0 };
                warehouse.WarehouseProducts ??= new List<WarehouseProduct>();
                warehouse.WarehouseProducts.Add(wp);
            }

            var oldQty = wp.Quantity;
            wp.Quantity += quantity;

            await _context.SaveChangesAsync();

            await _logService.LogAsync(new WarehouseLog
            {
                WarehouseId = warehouseId,
                WarehouseName = warehouse.Name,
                ProductId = productId,
                ProductName = product.Name,
                Action = "Added",
                OldQuantity = oldQty,
                NewQuantity = wp.Quantity,
                Timestamp = DateTime.UtcNow,
                UserId = GetCurrentUserId(),
                UserName = GetCurrentUserName()
            });
        }
        //public async Task UpdateQuantityAsync(WarehouseProduct wp)
        //{
        //    _context.WarehouseProducts.Update(wp);
        //    await _context.SaveChangesAsync();
        //}
        public async Task UpdateQuantityAsync(WarehouseProduct wp)
        {
            var existing = await _context.WarehouseProducts
                .Include(wp => wp.Warehouse)
                .Include(wp => wp.Product)
                .FirstOrDefaultAsync(x => x.WarehouseId == wp.WarehouseId && x.ProductId == wp.ProductId);

            if (existing == null) return;

            var oldQty = existing.Quantity;

            existing.Quantity = wp.Quantity;
            await _context.SaveChangesAsync();

            await _logService.LogAsync(new WarehouseLog
            {
                WarehouseId = wp.WarehouseId,
                WarehouseName = existing.Warehouse?.Name,
                ProductId = wp.ProductId,
                ProductName = existing.Product?.Name,
                Action = "Updated",
                OldQuantity = oldQty,
                NewQuantity = wp.Quantity,
                Timestamp = DateTime.UtcNow,
                UserId = GetCurrentUserId(),
                UserName = GetCurrentUserName()
            });
        }
        //public async Task RemoveProductAsync(WarehouseProduct wp)
        //{
        //    _context.WarehouseProducts.Remove(wp);
        //    await _context.SaveChangesAsync();
        //}
        public async Task RemoveProductAsync(WarehouseProduct wp)
        {
            var existing = await _context.WarehouseProducts
                .Include(wp => wp.Warehouse)
                .Include(wp => wp.Product)
                .FirstOrDefaultAsync(x => x.WarehouseId == wp.WarehouseId && x.ProductId == wp.ProductId);

            if (existing == null) return;

            _context.WarehouseProducts.Remove(existing);
            await _context.SaveChangesAsync();

            await _logService.LogAsync(new WarehouseLog
            {
                WarehouseId = wp.WarehouseId,
                WarehouseName = existing.Warehouse?.Name,
                ProductId = wp.ProductId,
                ProductName = existing.Product?.Name,
                Action = "Removed",
                OldQuantity = existing.Quantity,
                NewQuantity = 0,
                Timestamp = DateTime.UtcNow,
                UserId = GetCurrentUserId(),
                UserName = GetCurrentUserName()
            });
        }
    }
}
