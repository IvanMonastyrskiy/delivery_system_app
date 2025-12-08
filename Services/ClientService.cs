using DeliverySystemApp.Data;
using DeliverySystemApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystemApp.Services
{
    public class ClientService
    {
        private readonly AppDbContext _context;

        public ClientService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetClientsAsync()
        {
            return await _context.Clients
                .Include(c => c.Addresses) // Подгружаем адреса
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int id)
        {
            return await _context.Clients
                .Include(c => c.Orders)
                .Include(c => c.Addresses) // Подгружаем адреса
                .FirstOrDefaultAsync(c => c.ClientId == id);
        }

        public async Task<List<Order>> GetClientOrdersAsync(int clientId)
        {
            return await _context.Orders
                .Where(o => o.ClientId == clientId)
                .Include(o => o.OrderProducts)
                .Include(o => o.Client)
                    .ThenInclude(c => c.Addresses)
                .ToListAsync();
        }


        public async Task AddClientAsync(Client client, Address? address = null)
        {
            _context.Clients.Add(client);
            if (address != null)
            {
                address.Client = client;
                _context.Addresses.Add(address);
            }
            await _context.SaveChangesAsync();
        }

        public async Task AddAddressAsync(Address address)
        {
            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateClientAsync(Client client)
        {
            _context.Entry(client).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteClientAsync(int id)
        {
            var client = await _context.Clients.Include(c => c.Addresses).FirstOrDefaultAsync(c => c.ClientId == id);
            if (client != null)
            {
                _context.Addresses.RemoveRange(client.Addresses);
                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
            }
        }
    }
}
