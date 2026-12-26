using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.DAL.Models;

namespace Hotel.BLL.Interfaces
{
    public interface IHotelService
    {
        Task<List<DAL.Models.Hotel>> GetAllAsync();
        Task<DAL.Models.Hotel?> GetByIdAsync(int id);
    }
}
