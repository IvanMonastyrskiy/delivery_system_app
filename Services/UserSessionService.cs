using DeliverySystemApp.Models;
using System;

namespace DeliverySystemApp.Services
{
    public class UserSessionService
    {
        public Employee? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        public void SetUser(Employee user)
        {
            CurrentUser = user;
            NotifyStateChanged();
        }

        public void Logout()
        {
            CurrentUser = null;
            NotifyStateChanged();
        }
    }
}
