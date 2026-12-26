using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.DAL.Models;

namespace Hotel.BLL.Interfaces
{
    public interface IReservationService
    {
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut, int? ignoreReservationId = null);
        Task<(bool Success, string Message)> CreateReservationAsync(int userId, int roomId, DateTime checkIn, DateTime checkOut, int guestsCount);
        Task<List<Reservation>> GetByUserIdAsync(int userId);
        Task<List<Reservation>> GetAllAsync();
        Task<bool> CancelReservationAsync(int reservationId, int userId);
        Task<bool> UpdateStatusAsync(int reservationId, ReservationStatus status);
    }
}
