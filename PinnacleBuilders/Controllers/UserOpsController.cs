using DataAccessLayer.IRepo;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace PinnacleBuilders.Controllers
{
    public class UserOpsController : Controller
    {
        public readonly IUserDetail _userDetails;

        public UserOpsController(IUserDetail userDetails)
        {
            _userDetails = userDetails;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserDetails data)
        {
            if (ModelState.IsValid)
            {
                await _userDetails.AddUser(data);
                return RedirectToAction("Index");
            }
            return View();

        }

        public async Task<IActionResult> Index()
        {
            var res = await _userDetails.GetAllUsers();
            return View(res);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            var res = await _userDetails.GetUserById(Id);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UserDetails data)
        {
            if (ModelState.IsValid)
            {
                await _userDetails.EditUser(data);
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int Id)
        {
            var res = await _userDetails.GetUserById(Id);
            return View(res);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int Id)
        {
            await _userDetails.DeleteUser(Id);
            return RedirectToAction("Index");
        }
    }
}
