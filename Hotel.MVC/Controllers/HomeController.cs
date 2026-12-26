using Hotel.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Hotel.BLL.Interfaces;
using Hotel.BLL.Models;

namespace Hotel.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHotelService _hotelService;
        private readonly IRoomService _roomService;

        public HomeController(IHotelService hotelService, IRoomService roomService)
        {
            _hotelService = hotelService;
            _roomService = roomService;
        }

        public async Task<IActionResult> Index(RoomFilter filter)
        {
            ViewBag.Hotels = await _hotelService.GetAllAsync();
            ViewBag.Filter = filter;
            var rooms = await _roomService.GetFilteredRoomsAsync(filter);
            return View(rooms);
        }

        public async Task<IActionResult> Details(int id)
        {
            var room = await _roomService.GetByIdAsync(id);
            if (room == null) return NotFound();
            return View(room);
        }
    }
}