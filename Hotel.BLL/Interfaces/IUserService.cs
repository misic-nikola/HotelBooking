using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.DAL.Models;

namespace Hotel.BLL.Interfaces
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string email, string password);
        Task<(bool Success, string Message)> RegisterAsync(string fullName, string email, string password);
        Task<User?> GetByIdAsync(int id);
    }
}