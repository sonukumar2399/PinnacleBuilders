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
    public class AdminUserBL :IAdminUser
    {
        public readonly AppDb _db;
        public AdminUserBL(AppDb db) { 
            _db=db;
        }

        public async Task<bool> AddAdminUser(AdminUser adminUser)
        {
            _db.AdminUsers.Add(adminUser);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Authenticate(AdminUser adminUser)
        {
            var user = await _db.AdminUsers.FirstOrDefaultAsync(a => a.EmailId == adminUser.EmailId && a.Password == adminUser.Password);
            return user != null;
        }
    }
}
