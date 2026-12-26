using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.BLL.Interfaces;
using Hotel.DAL;
using Hotel.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel.BLL.Services
{
    public class ReservationService : IReservationService
    {
        private readonly HotelDbContext _context;

        public ReservationService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut, int? ignoreReservationId = null)
        {
            return !await _context.Reservations.AnyAsync(r =>
                r.RoomId == roomId &&
                (ignoreReservationId == null || r.Id != ignoreReservationId.Value) &&
                (r.Status == ReservationStatus.NaCekanju || r.Status == ReservationStatus.Odobrena) &&
                checkIn.Date < r.CheckOutDate.Date &&
                checkOut.Date > r.CheckInDate.Date);
        }

        public async Task<(bool Success, string Message)> CreateReservationAsync(
            int userId, int roomId, DateTime checkIn, DateTime checkOut, int guestsCount)
        {
            if (checkIn.Date < DateTime.Today)
                return (false, "Datum dolaska ne može biti u prošlosti.");

            if (checkOut.Date <= checkIn.Date)
                return (false, "Datum odlaska mora biti bar jedan dan posle datuma dolaska.");

            var room = await _context.Rooms.FindAsync(roomId);
            if (room == null || !room.IsActive)
                return (false, "Izabrana soba ne postoji ili nije dostupna.");

            if (guestsCount < 1 || guestsCount > room.Capacity)
                return (false, $"Broj gostiju mora biti između 1 i {room.Capacity}.");

            var available = await IsRoomAvailableAsync(roomId, checkIn, checkOut);
            if (!available)
                return (false, "Soba je već zauzeta u izabranom terminu.");

            int nights = (checkOut.Date - checkIn.Date).Days;
            decimal totalPrice = nights * room.PricePerNight;

            var reservation = new Reservation
            {
                UserId = userId,
                RoomId = roomId,
                CheckInDate = checkIn.Date,
                CheckOutDate = checkOut.Date,
                GuestsCount = guestsCount,
                TotalPrice = totalPrice,
                Status = ReservationStatus.NaCekanju,
                CreatedAt = DateTime.Now
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return (true, $"Rezervacija je uspešno kreirana! Broj noćenja: {nights}, ukupna cena: {totalPrice:N2} RSD.");
        }

        public async Task<List<Reservation>> GetByUserIdAsync(int userId)
        {
            return await _context.Reservations
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.Hotel)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Reservation>> GetAllAsync()
        {
            return await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.Hotel)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> CancelReservationAsync(int reservationId, int userId)
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == reservationId && r.UserId == userId);

            if (reservation == null || reservation.Status == ReservationStatus.Otkazana)
                return false;

            reservation.Status = ReservationStatus.Otkazana;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int reservationId, ReservationStatus status)
        {
            var reservation = await _context.Reservations.FindAsync(reservationId);
            if (reservation == null)
                return false;

            reservation.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}