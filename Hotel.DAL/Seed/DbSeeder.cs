using Hotel.DAL.Models;
using System.Security.Cryptography;
using System.Text;

namespace Hotel.DAL.Seed
{
    public static class DbSeeder
    {
        public static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static void Seed(HotelDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Roles.Any())
            {
                context.Roles.AddRange(new Role { Name = "Admin" }, new Role { Name = "User" });
                context.SaveChanges();
            }

            if (!context.Users.Any())
            {
                var adminRole = context.Roles.First(r => r.Name == "Admin");
                var userRole = context.Roles.First(r => r.Name == "User");

                context.Users.AddRange(
                    new User { FullName = "Admin Hotela", Email = "admin@hotel.rs", PasswordHash = HashPassword("admin123"), RoleId = adminRole.Id },
                    new User { FullName = "Marko Marković", Email = "marko@gmail.com", PasswordHash = HashPassword("user123"), RoleId = userRole.Id }
                );
                context.SaveChanges();
            }

            if (!context.Hotels.Any())
            {
                var h1 = new Models.Hotel { Name = "Hotel Vojvodina", City = "Zrenjanin", Address = "Trg slobode 3", Description = "Gradski hotel u centru.", Stars = 4 };
                var h2 = new Models.Hotel { Name = "Hotel Park", City = "Novi Sad", Address = "Novosadskog sajma 35", Description = "Hotel pored parka.", Stars = 5 };
                context.Hotels.AddRange(h1, h2);
                context.SaveChanges();

                context.Rooms.AddRange(
                    new Room { RoomNumber = "101", Title = "Jednokrevetna standard", Capacity = 1, PricePerNight = 4500, Description = "Standardna soba.", HotelId = h1.Id },
                    new Room { RoomNumber = "102", Title = "Dvokrevetna klasik", Capacity = 2, PricePerNight = 6800, Description = "Klasična soba.", HotelId = h1.Id },
                    new Room { RoomNumber = "201", Title = "Porodični apartman", Capacity = 4, PricePerNight = 11500, Description = "Apartman za porodicu.", HotelId = h1.Id },
                    new Room { RoomNumber = "301", Title = "Deluxe dvokrevetna", Capacity = 2, PricePerNight = 9200, Description = "Pogled na park.", HotelId = h2.Id },
                    new Room { RoomNumber = "401", Title = "Predsednički apartman", Capacity = 4, PricePerNight = 18500, Description = "Luksuzni apartman.", HotelId = h2.Id }
                );
                context.SaveChanges();
            }
        }
    }
}