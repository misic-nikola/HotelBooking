using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.BLL.Interfaces;
using Hotel.DAL;
using Microsoft.EntityFrameworkCore;

namespace Hotel.BLL.Services
{
    public class HotelService : IHotelService
    {
        private readonly HotelDbContext _context;

        public HotelService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<List<DAL.Models.Hotel>> GetAllAsync()
        {
            return await _context.Hotels
                .Include(h => h.Rooms)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }

        public async Task<DAL.Models.Hotel?> GetByIdAsync(int id)
        {
            return await _context.Hotels
                .Include(h => h.Rooms)
                .FirstOrDefaultAsync(h => h.Id == id);
        }
    }
}
