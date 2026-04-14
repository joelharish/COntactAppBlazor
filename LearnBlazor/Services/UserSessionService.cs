using LearnBlazor.Models;

namespace LearnBlazor.Services
{
    public class UserSessionService
    {
        public Users? CurrentUsers { get; private set; }

        public bool IsLoggedIn => CurrentUsers != null;

        public event Action? OnChange;

        public void Login(Users users)
        {
            CurrentUsers = users;
            OnChange?.Invoke();
        }

        public void Logout()
        {
            CurrentUsers = null;
            OnChange?.Invoke();
        }
    }
}
