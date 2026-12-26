using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.BLL.Interfaces;
using Hotel.BLL.Models;
using Hotel.DAL;
using Hotel.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel.BLL.Services
{
    public class RoomService : IRoomService
    {
        private readonly HotelDbContext _context;

        public RoomService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<List<Room>> GetFilteredRoomsAsync(RoomFilter filter)
        {
            var query = _context.Rooms
                .Include(r => r.Hotel)
                .Where(r => r.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.City))
                query = query.Where(r => r.Hotel.City.ToLower().Contains(filter.City.ToLower()));

            if (filter.HotelId.HasValue)
                query = query.Where(r => r.HotelId == filter.HotelId.Value);

            if (filter.MinCapacity.HasValue)
                query = query.Where(r => r.Capacity >= filter.MinCapacity.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(r => r.PricePerNight <= filter.MaxPrice.Value);

            if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue && filter.CheckInDate < filter.CheckOutDate)
            {
                var checkIn = filter.CheckInDate.Value.Date;
                var checkOut = filter.CheckOutDate.Value.Date;

                query = query.Where(r => !r.Reservations.Any(res =>
                    (res.Status == ReservationStatus.NaCekanju || res.Status == ReservationStatus.Odobrena) &&
                    checkIn < res.CheckOutDate && checkOut > res.CheckInDate));
            }

            return await query.OrderBy(r => r.PricePerNight).ToListAsync();
        }

        public async Task<List<Room>> GetAllAsync()
        {
            return await _context.Rooms
                .Include(r => r.Hotel)
                .OrderBy(r => r.Hotel.Name)
                .ThenBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            return await _context.Rooms
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task AddAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Room room)
        {
            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room != null)
            {
                room.IsActive = false;
                await _context.SaveChangesAsync();
            }
        }
    }
}