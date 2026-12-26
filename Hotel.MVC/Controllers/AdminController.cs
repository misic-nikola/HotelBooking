using Hotel.BLL.Interfaces;
using Hotel.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IRoomService _roomService;
        private readonly IHotelService _hotelService;

        public AdminController(
            IReservationService reservationService,
            IRoomService roomService,
            IHotelService hotelService)
        {
            _reservationService = reservationService;
            _roomService = roomService;
            _hotelService = hotelService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Reservations = await _reservationService.GetAllAsync();
            ViewBag.Rooms = await _roomService.GetAllAsync();
            ViewBag.Hotels = await _hotelService.GetAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, ReservationStatus status)
        {
            await _reservationService.UpdateStatusAsync(id, status);
            TempData["Success"] = "Status rezervacije je ažuriran.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddRoom(Room room)
        {
            await _roomService.AddAsync(room);
            TempData["Success"] = "Nova soba je dodata.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            await _roomService.DeleteAsync(id);
            TempData["Success"] = "Soba je deaktivirana.";
            return RedirectToAction(nameof(Index));
        }
    }
}