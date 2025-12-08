using DeliverySystemApp.Models;
using System;

namespace DeliverySystemApp.Services
{
    public class UserSessionService
    {
        public Employee? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        public string? CurrentRole
        {
            get
            {
                if (CurrentUser == null)
                    return null;
                if (!string.IsNullOrWhiteSpace(CurrentUser.Position?.Name))
                    return CurrentUser.Position.Name.Trim();
                return CurrentUser.PositionId switch
                {
                    1 => "Курьер",
                    2 => "Сборщик",
                    3 => "Менеджер",
                    4 => "Администратор",
                    100 => "Неопределено",
                    _ => null
                };
            }
        }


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
        public bool HasRole(params string[] roles)
        {
            return CurrentRole != null && roles.Contains(CurrentRole);
        }

    }
}
