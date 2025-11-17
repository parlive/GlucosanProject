using Glucosan.Core.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SignInManager<GLUser> _signInManager;


        public HomeController(SignInManager<GLUser> signInManager, ILogger<HomeController> logger)
        {
            _logger = logger;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return Redirect("~/Account/Login");
            //if (_signInManager.IsSignedIn(User))
            //{
            //    if (User.IsInRole("Admin"))
            //        return Redirect("~/Admin/Home/Index");
            //    else
            //        return Redirect("~/User/Home/Index");

            //}
            //return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error(int id)
        {
            ErrorViewModel errorModel = new ErrorViewModel();
            switch (id) 
            {
                case 1:
                    errorModel.RequestId = id.ToString();
                    errorModel.Title = "مجوز دسترسی";
                    errorModel.Body = "کاربر گرامی شما مجوز دسترسی به این صفحه را ندارید.";
                    errorModel.RequestType = "card-inverse card-warning";
                    break; 
                case 2:
                    errorModel.RequestId = id.ToString();
                    errorModel.Title = "موجود نیست";
                    errorModel.Body = "صفحه درخواستی موجود نیست.";
                    errorModel.RequestType = "card-secondary";
                    break; 
                case 3:
                    errorModel.RequestId = id.ToString();
                    errorModel.Title = "خطای سیستم ";
                    errorModel.Body = "سیستم دچار خطا شده است.";
                    errorModel.RequestType = "card-danger";
                    break; 
                case 4:
                    break;

            }

            return View(errorModel);
        }
    }
}
