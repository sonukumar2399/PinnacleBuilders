using DataAccessLayer.IRepo;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repo
{
    public class UserDetailBL :IUserDetail
    {
        public readonly AppDb _db;

        public UserDetailBL(AppDb db)
        {
            _db = db;
        }

        public async Task<bool> AddUser(UserDetails user)
        {
            _db.UserDetails.Add(user);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUser(int userId)
        {
            var user = await _db.UserDetails.FindAsync(userId);
            if (user == null) return false;
            _db.UserDetails.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }


        public async Task<IEnumerable<UserDetails>> GetAllUsers()
        {
            return await _db.UserDetails.ToListAsync();
        }

        public async Task<UserDetails> GetUserById(int userId)
        {
            return await _db.UserDetails.FindAsync(userId);
        }

        public async Task<bool> EditUser(UserDetails user)
        {
            var existingUser = await _db.UserDetails.FindAsync(user.Id);
            if (existingUser == null) return false;
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.EmailId = user.EmailId;
            existingUser.Max_Budget = user.Max_Budget;
            existingUser.Phone = user.Phone;
            existingUser.Location = user.Location;
            existingUser.Property_Type = user.Property_Type;
            _db.UserDetails.Update(existingUser);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
