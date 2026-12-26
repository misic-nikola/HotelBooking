using Hotel.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hotel.MVC.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<IActionResult> Create(int roomId, DateTime checkInDate, DateTime checkOutDate, int guestsCount)
        {
            var (ok, msg) = await _reservationService.CreateReservationAsync(
                CurrentUserId, roomId, checkInDate, checkOutDate, guestsCount);

            TempData[ok ? "Success" : "Error"] = msg;
            return ok
                ? RedirectToAction(nameof(MyReservations))
                : RedirectToAction("Details", "Home", new { id = roomId });
        }

        public async Task<IActionResult> MyReservations()
        {
            var reservations = await _reservationService.GetByUserIdAsync(CurrentUserId);
            return View(reservations);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var ok = await _reservationService.CancelReservationAsync(id, CurrentUserId);
            TempData[ok ? "Success" : "Error"] = ok
                ? "Rezervacija je otkazana."
                : "Nije moguće otkazati ovu rezervaciju.";

            return RedirectToAction(nameof(MyReservations));
        }
    }
}