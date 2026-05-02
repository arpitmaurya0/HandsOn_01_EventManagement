using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MyClassLibrary.IEvent;
using MyClassLibrary.Models;

namespace HandsOn_LibraryManagement.Controllers
{
    public class UsersController1 : Controller
    {

        public readonly IRepository _irepo;

        public UsersController1(IRepository irepo)
        {
            _irepo = irepo;
        }

        [HttpGet]
        public IActionResult AddUsers()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddUsers(UserDetails data)
        {

            var res = _irepo.AddUser(data);
            if(res == true)
            {
                return RedirectToAction("AllUsersList");
            }
            else
            {
                return View();
            }
            
        }

        [HttpGet]
        public IActionResult EditUers(int Id)
        {
            var res = _irepo.GetUser(Id);
            return View(res);
        }

        [HttpPost]
        public IActionResult EditUers(UserDetails data)
        {
            if(ModelState.IsValid)
            {
                
                 var res = _irepo.EditUser(data);
                if(res == true)
                {
                    return RedirectToAction("AllUsersList");
                }
                else
                {
                    ViewData["error"] = "Please fill valid info";
                    return View(data);
                }
            }
            return View(data);
        }

        [HttpGet]
        public IActionResult AllUsersList()
        {
            var res = _irepo.GetUsersList();
            return View(res);
            
        }
    }
}
