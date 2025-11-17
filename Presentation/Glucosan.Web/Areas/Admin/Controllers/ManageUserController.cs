using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Glucosan.Core.Domain;
using Glucosan.Core.ViewModels.AccountViewModels;
using Glucosan.Core.ViewModels.ManageUserViewModels;
using Glucosan.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Glucosan.Web.Areas.Admin.Controllers

{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class ManageUserController : Controller
    {
        private readonly UserManager<GLUser> _userManager;
        private readonly RoleManager<GLRole> _roleManager;
        private readonly GlucosanContext _context;


        public ManageUserController(GlucosanContext context, UserManager<GLUser> userManager, RoleManager<GLRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = _userManager.Users.Include(a=>a.Unit)
                .Select(u => new EditUserViewModel()
                { Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    FullName=u.FullName,
                    UnitID=u.UnitID,
                    UnitName=u.Unit.UnitName,
                   UserDegrees=u.UserDegrees,

        }).ToList();
            return View(model);
        }

        [HttpGet]
        public JsonResult GetUnitList(int Id)
        {
            var UnitList = new SelectList(_context.Units.Where(a => a.OrganizationID == Id), "Id", "UnitName");
            return Json(UnitList);

        }

        [HttpGet]
        public IActionResult AddUser()
        {
            ViewData["Title"] = "ثبت کاربر جدید";
            ViewData["OrganizationID"] = new SelectList(_context.Organizations, "Id", "OrganizationName");
            ViewData["UnitID"] = new SelectList(_context.Units, "Id", "UnitName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new GLUser()
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    UnitID= model.UnitID,
                    UserDegrees= model.UserDegrees,
                    FullName= model.FullName,
                    Mobile=model.Mobile,
                    InternalTell=model.InternalTell
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {

                    var result2 = await _userManager.AddToRoleAsync(user, "User");
                    if (result2.Succeeded)
                    {


                    }

                    return RedirectToAction("Index", "ManageUser", new { id = 1 ,Areas="Admin"});
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

            }
            ViewData["Title"] = "ثبت کاربر جدید";
            ViewData["OrganizationID"] = new SelectList(_context.Organizations, "Id", "OrganizationName");
            ViewData["UnitID"] = new SelectList(_context.Units, "Id", "UnitName");
            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();


            EditUserViewModel model = new EditUserViewModel();
            model.UserName = user.UserName;
            model.FullName = user.FullName;
            model.UnitID = user.UnitID;
            model.OrganizationID = _context.Units.Where(a=>a.Id==user.UnitID).Select(a=>a.OrganizationID).FirstOrDefault();
            model.UserDegrees = user.UserDegrees;
            model.Email = user.Email;
            model.InternalTell = user.InternalTell;
            model.Mobile = user.Mobile;

            ViewData["Title"] = "ویرایش کاربر ";
            ViewData["OrganizationID"] = new SelectList(_context.Organizations, "Id", "OrganizationName");
            ViewData["UnitID"] = new SelectList(_context.Units, "Id", "UnitName");
            return View(model);
        }

      


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(string id, EditUserViewModel model)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(model.UserName)) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            user.UserName = model.UserName;
            user.FullName = model.FullName;
            user.UnitID = model.UnitID;
            user.UserDegrees = model.UserDegrees;
            user.Email = model.Email;
            user.InternalTell = model.InternalTell;
            user.Mobile = model.Mobile;


            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded) return RedirectToAction("index");

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            ViewData["Title"] = "ویرایش کاربر ";
            ViewData["OrganizationID"] = new SelectList(_context.Organizations, "Id", "OrganizationName");
            ViewData["UnitID"] = new SelectList(_context.Units, "Id", "UnitName");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> SetPassword(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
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
        public async Task<IActionResult> SetPassword(string id, SetPasswordViewModel model)
        {
            if (string.IsNullOrEmpty(id))  return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            //user.PasswordHash = model.NewPassword;
            string code = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result=await _userManager.ResetPasswordAsync(user, code, model.NewPassword);

            if (result.Succeeded) return RedirectToAction("index");

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> AddUserToRole(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            var roles = _roleManager.Roles.ToList();
            var model = new AddUserToRoleViewModel() { UserId = id };

            foreach (var role in roles)
            {
                if (!await _userManager.IsInRoleAsync(user, role.Name))
                {
                    model.UserRoles.Add(new UserRolesViewModel()
                    {
                        RoleName = role.Name
                    });
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUserToRole(AddUserToRoleViewModel model)
        {
            if (model == null) return NotFound();
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return NotFound();
            var requestRoles = model.UserRoles.Where(r => r.IsSelected)
                .Select(u => u.RoleName)
                .ToList();
            var result = await _userManager.AddToRolesAsync(user, requestRoles);

            if (result.Succeeded) return RedirectToAction("index");

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUserFromRole(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            var roles = _roleManager.Roles.ToList();
            var model = new AddUserToRoleViewModel() { UserId = id };

            foreach (var role in roles)
            {
                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    model.UserRoles.Add(new UserRolesViewModel()
                    {
                        RoleName = role.Name
                    });
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUserFromRole(AddUserToRoleViewModel model)
        {
            if (model == null) return NotFound();
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return NotFound();
            var requestRoles = model.UserRoles.Where(r => r.IsSelected)
                .Select(u => u.RoleName)
                .ToList();
            var result = await _userManager.RemoveFromRolesAsync(user, requestRoles);

            if (result.Succeeded) return RedirectToAction("index");

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            await _userManager.DeleteAsync(user);

            return RedirectToAction("Index");
        }
    }
}