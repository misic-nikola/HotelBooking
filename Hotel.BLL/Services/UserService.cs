using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.BLL.Interfaces;
using Hotel.DAL;
using Hotel.DAL.Models;
using Hotel.DAL.Seed;
using Microsoft.EntityFrameworkCore;

namespace Hotel.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly HotelDbContext _context;

        public UserService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var hash = DbSeeder.HashPassword(password);
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && u.PasswordHash == hash);
        }

        public async Task<(bool Success, string Message)> RegisterAsync(string fullName, string email, string password)
        {
            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower()))
                return (false, "Korisnik sa ovom email adresom već postoji.");

            var userRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (userRole == null)
                return (false, "Podrazumevana uloga 'User' ne postoji u bazi.");

            var user = new User
            {
                FullName = fullName.Trim(),
                Email = email.Trim().ToLower(),
                PasswordHash = DbSeeder.HashPassword(password),
                RoleId = userRole.Id
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, "Registracija je uspešna! Možete se prijaviti.");
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}