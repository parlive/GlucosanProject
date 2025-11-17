using Glucosan.Core.Domain;
using Glucosan.Core.ViewModels.AccountViewModels;
using Glucosan.Web.Authorization.ClaimBasedAuthorization;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<GLUser> _userManager;
        private readonly SignInManager<GLUser> _signInManager;
        private readonly RoleManager<GLRole> _roleManager;


        //private readonly IMessageSender _messageSender;

        public AccountController(UserManager<GLUser> userManager,
            SignInManager<GLUser> signInManager,
            RoleManager<GLRole> roleManager)
        //SignInManager<IdentityUser> signInManager, IMessageSender messageSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            //_messageSender = messageSender;
            _roleManager = roleManager;
        }







        public IActionResult _Login(string returnUrl = null)
        {

            if (_signInManager.IsSignedIn(User))
            {
                if (User.IsInRole("Admin"))
                    return Redirect("~/Admin/Home/Index");
                else
                    return Redirect("~/User/Home/Index");

            }

            var model = new LoginViewModel()
            {
                ReturnUrl = returnUrl,
            };

            ViewData["returnUrl"] = returnUrl;
            return PartialView("_Login", model);
        } 


        [HttpGet]
        public async Task<IActionResult> LoginAsync(string returnUrl = null)
        {

            if (_signInManager.IsSignedIn(User))
            {
                string _userId = _userManager.GetUserId(User);
                var user = await _userManager.FindByIdAsync(_userId);
                // Get the roles for the user
                var roles = await _userManager.GetRolesAsync(user);


                if (roles.FirstOrDefault() == "Admin")
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                else
                if (roles.FirstOrDefault() == "User")
                {
                    if(User.HasClaim(ClaimStore.UserAccess, TicketControllerClaimValues.TicketInbox))
                        return RedirectToAction("Index", "Tickets", new { area = "User", Id = "Inbox" });
                    else
                        return RedirectToAction("Index", "Tickets", new { area = "User", Id = "OutBox" });

                }
                else
                    return Redirect("~/Home/Error/1");

            }

            var model = new LoginViewModel()
            {
                ReturnUrl = returnUrl,
            };

            ViewData["returnUrl"] = returnUrl;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (_signInManager.IsSignedIn(User))
                return RedirectToAction("Index", "Home");

            model.ReturnUrl = returnUrl;

            ViewData["returnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.UserName, model.Password, model.RememberMe, true);

                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        return LocalRedirect(returnUrl);

                    var user = await _userManager.FindByNameAsync(model.UserName);
                    // Get the roles for the user
                    var roles = await _userManager.GetRolesAsync(user);


                    if (roles.FirstOrDefault() == "Admin")
                        return RedirectToAction("Index", "Home", new { area = "Admin" });
                    else
                    if (roles.FirstOrDefault() == "User")
                    {
                        if(user.UnitID==1)
                            return RedirectToAction("Index", "Tickets", new { area = "User", Id = "Inbox" });
                        else
                            return RedirectToAction("Index", "Tickets", new { area = "User", Id = "OutBox" });

                    }
                    else
                        return Redirect("~/Home/Error/1");

                }

                if (result.IsLockedOut)
                {
                    ViewData["ErrorMessage"] = "اکانت شما به دلیل پنج بار ورود ناموفق به مدت پنج دقیقه قفل شده است";
                    return View(model);
                }

                ModelState.AddModelError("", "رمزعبور یا نام کاربری اشتباه است");
            }
            return View(model);
        }

        public IActionResult AccessDenied()
        {
            //ViewData["msg"] = "You do not have access to this resource.";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IsEmailInUse(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return Json(true);

            var msg = "This email already exists";
            return Json(msg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IsUserNameInUse(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null) return Json(true);
            var msg = "This User name already exists";

            return Json(msg);
        }


       

    }
}
