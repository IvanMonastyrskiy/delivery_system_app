using DeliverySystemApp.Data;
using DeliverySystemApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystemApp.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Order>> GetOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Courier)
                .Include(o => o.Picker)
                .ToListAsync();
        }
        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.Client)     
                    .ThenInclude(c => c.Addresses)   
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product) 
                .Include(o => o.Picker)
                .Include(o => o.Courier)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        //public async Task<Order?> GetOrderByIdAsync(int id)
        //{
        //    return await _context.Orders
        //        .Include(o => o.Client)
        //        .Include(o => o.Courier)
        //        .Include(o => o.Picker)
        //        .Include(o => o.OrderProducts)
        //            .ThenInclude(op => op.Product)
        //        .FirstOrDefaultAsync(o => o.OrderId == id);
        //}
        public async Task<int> CreateOrderAsync(Order order, List<OrderProduct> products)
        {
            try
            {
                if (order.TotalPrice == null || order.TotalPrice == 0)
                {
                    order.TotalPrice = products.Sum(p => (double)(p.Product?.Price ?? 0) * p.Quantity);
                }
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                foreach (var p in products)
                {
                    p.OrderId = order.OrderId;
                    p.Product = null;
                    _context.OrderProducts.Add(p);
                }
                await _context.SaveChangesAsync();
                return order.OrderId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении заказа: {ex.Message}. Inner: {ex.InnerException?.Message}");
                throw;
            }
        }

        public async Task UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<Order?> GetOrderForEditAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Courier)
                .Include(o => o.Picker)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        public async Task UpdateOrderFullAsync(Order order, List<OrderProduct> newProducts)
        {
            try
            {
                _context.Orders.Update(order);
                var existingProducts = _context.OrderProducts
                    .Where(op => op.OrderId == order.OrderId);
                _context.OrderProducts.RemoveRange(existingProducts);
                foreach (var p in newProducts)
                {
                    p.OrderId = order.OrderId;
                    p.Product = null;
                    _context.OrderProducts.Add(p);
                }
                order.TotalPrice = newProducts.Sum(p => (double)(p.Product?.Price ?? 0) * p.Quantity);

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message} | Inner: {ex.InnerException?.Message}");
                throw;
            }
        }
    }
}
