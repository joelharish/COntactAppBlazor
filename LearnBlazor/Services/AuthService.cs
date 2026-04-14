using LearnBlazor.Data;
using LearnBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnBlazor.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        public AuthService(AppDbContext db)
        {
            _db = db;
        }

        //Register a new user
        public async Task<(bool Success, string Message)> RegisterAsync(string username, string email, string password)
        {
            bool exists = await _db.Users.AnyAsync(u => u.Username == username || u.Email == email);

            if (exists)
            {
                return (false, "User already registered");
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new Users
            {
                Username = username,
                Email = email,
                PasswordHash = hashedPassword
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return(true, "Registration successful");
        }

        //Login user

        public async Task<(bool Success, Users? users, string Message)> LoginAsync(string username, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return (false, null, "User not found");
            }

            var valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!valid)
            {
                return (false, null, "Invalid username or password");
            }

            return (true, user, "Login successful!");
        }
    }
}
