using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.IRepo
{
    public interface IUserDetail
    {
        Task<bool> AddUser(UserDetails user);

        Task<bool>EditUser(UserDetails user);

        Task<bool> DeleteUser(int userId);

        Task<UserDetails> GetUserById(int userId);

        Task<IEnumerable<UserDetails>> GetAllUsers();

    }
}
