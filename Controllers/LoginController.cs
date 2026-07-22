using Microsoft.AspNetCore.Mvc;
using weblogin.Models;
using System.Linq;

namespace weblogin.Controllers

{
    public class LoginController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        
       

        [HttpPost]
        public IActionResult Verify(userModel usr)
        {
            var user = UserStore.Users.FirstOrDefault(x =>
                x.username == usr.username &&
                x.password == usr.password);

            if (user != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return Content("Invalid Username or Password");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(userModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            UserStore.Users.Add(new userModel
            {
                Id = UserStore.Users.Count + 1,
                Name = model.Name,
                username = model.username,
                Email = model.Email,
                password = model.password
            });

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(userModel usr)
        {
            var user = UserStore.Users.FirstOrDefault(x =>
                x.Email == usr.Email);

            if (user == null)
            {
                return Content("Email not found.");
            }

            if (usr.password != usr.ConfirmPassword)
            {
                return Content("Password and Confirm Password do not match.");
            }

            user.password = usr.password;

            return RedirectToAction("Login");
        }

        public IActionResult ShowUsers()
        {
            return View(UserStore.Users);
        }



    }
}
