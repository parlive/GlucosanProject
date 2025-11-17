using AspNetCoreHero.ToastNotification.Abstractions;
using Glucosan.Core.Domain;
using Glucosan.Core.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "User,Admin")]
    public class HomeController : Controller
    {
        private readonly UserManager<GLUser> _userManager;
        private readonly SignInManager<GLUser> _signInManager;

        private readonly INotyfService _notyf;
        private void Notify()
        {
            //_notyf.Success("Success Notification");
            //_notyf.Success("Success Notification that closes in 10 Seconds.", 10);
            //_notyf.Error("Some Error Message");
            //_notyf.Warning("Some Error Message");
            //_notyf.Information("Information Notification - closes in 4 seconds.", 4);
            //_notyf.Custom("Custom Notification <br><b><i>closes in 5 seconds.</i></b></p>", 5, "indigo", "fa fa-gear");
            //_notyf.Custom("Custom Notification - closes in 5 seconds.", 5, "whitesmoke", "fa fa-gear");
            //_notyf.Custom("Custom Notification - closes in 10 seconds.", 10, "#B600FF", "fa fa-home");

            if (TempData["NotifyText"] != null)
            {

                switch (TempData["NotifyType"].ToString())
                {
                    case "Success":
                        _notyf.Success(TempData["NotifyText"].ToString(), 5);
                        break;
                    case "Error":
                        _notyf.Error(TempData["NotifyText"].ToString(), 5);
                        break;
                    case "Information":
                        _notyf.Information(TempData["NotifyText"].ToString(), 5);
                        break;
                    case "Warning":
                        _notyf.Warning(TempData["NotifyText"].ToString(), 5);
                        break;
                }
            }
        }
        public HomeController(UserManager<GLUser> userManager, SignInManager<GLUser> signInManager, INotyfService notyf)
        {
            _notyf = notyf;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Index()
        {
            Notify();
            return View();
        } 
        
        public IActionResult Profile()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword()
        {
            string _userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(_userId);

           
            if (user == null) return NotFound();

            SetPasswordViewModel model = new SetPasswordViewModel();
            model.Id = user.Id;
            model.UserName = user.UserName;
            model.FullName = user.FullName;
            model.NewPassword = "";
            model.ConfirmPassword = "";

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(SetPasswordViewModel model)
        {
            string _userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(_userId);

            if (string.IsNullOrEmpty(_userId)) return NotFound();
            if (user == null) return NotFound();

            //user.PasswordHash = model.NewPassword;
            string code = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, code, model.NewPassword);

            if (result.Succeeded)
            {
                
                    TempData["NotifyText"] = "تغییر گذرواژه با موفقیت انجام شد";
                    TempData["NotifyType"] = "Success";
               
                return RedirectToAction("index");
            }
            else
            {
                TempData["NotifyText"] = "خطا در ارسال اطلاعات رخ داده است";
                TempData["NotifyType"] = "Error";

            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

    }
}
