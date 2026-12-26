using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.BLL.Models;
using Hotel.DAL.Models;

namespace Hotel.BLL.Interfaces
{
    public interface IRoomService
    {
        Task<List<Room>> GetFilteredRoomsAsync(RoomFilter filter);
        Task<List<Room>> GetAllAsync();
        Task<Room?> GetByIdAsync(int id);
        Task AddAsync(Room room);
        Task UpdateAsync(Room room);
        Task DeleteAsync(int id);
    }
}
