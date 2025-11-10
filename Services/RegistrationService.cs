using BCrypt.Net;
using DeliverySystemApp.Data;
using DeliverySystemApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliverySystemApp.Services
{
    internal class RegistrationService
    {
        private readonly AppDbContext _context;
        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }
        public bool CheckRegistrData(string name, string surname, string phone, string pass)
        {
            if (CheckName(name) && CheckName(surname) && CheckPhoneNum(phone) && CheckPassword(pass)) return true;
            return false;
        }
        public bool CheckPhoneNum(string phone)
        {
            if (phone.Length != 11 || !phone.StartsWith("79")) return false;
            return true;
        }
        public bool CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            char firstChar = name[0];
            if (char.IsLower(firstChar) || name.Length > 30)
                return false;

            return true;
        }
        public bool CheckPassword(string pass)
        {
            if (string.IsNullOrWhiteSpace(pass)) return false;
            return true;
        }

        public async Task AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> PhoneExistsAsync(string phone)
        {
            return await _context.Employees.AnyAsync(e => e.Phone == phone);
        }

        public async Task<string> HashPassAsync(string password)
        {
            return await Task.Run(() =>
            {
                return BCrypt.Net.BCrypt.HashPassword(password);
            });
        }
    }
}
