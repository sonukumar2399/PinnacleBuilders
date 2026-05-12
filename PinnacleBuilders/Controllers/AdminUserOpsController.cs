using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace PinnacleBuilders.Controllers
{
    public class AdminUserOpsController : Controller
    {
        public readonly DataAccessLayer.IRepo.IAdminUser _adminUser;

        public AdminUserOpsController(DataAccessLayer.IRepo.IAdminUser adminUser)
        {
            _adminUser = adminUser;
        }


        [HttpGet]
        public IActionResult AddAdminUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddAdminUser(AdminUser data)
        {
            if (ModelState.IsValid)
            {
                await _adminUser.AddAdminUser(data);
                return RedirectToAction("Login");
            }
            return View();

        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(AdminUser data)
        {
            if (ModelState.IsValid)
            {
                await _adminUser.Authenticate(data);
                return RedirectToAction("Index", "UserOps");
            }
            return View();

        }
    }
}
