// Services/LoginService.cs
using DeliverySystemApp.Data;
using DeliverySystemApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystemApp.Services
{
    internal class LoginService
    {
        private readonly AppDbContext _context;
        private readonly UserSessionService _session;

        public LoginService(AppDbContext context, UserSessionService session)
        {
            _context = context;
            _session = session;
        }

        public async Task<bool> AuthenticateUserAsync(string phone, string password)
        {
            var user = await _context.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(p => p.Phone == phone);
            if (user == null)
                return false;
            bool verified = BCrypt.Net.BCrypt.Verify(password, user.Password);
            if (verified)
            {
                _session.SetUser(user);
                return true;
            }

            return false;
        }
        public void SetSession(Employee employee)
        {
            _session.SetUser(employee);
        }

    }
}
