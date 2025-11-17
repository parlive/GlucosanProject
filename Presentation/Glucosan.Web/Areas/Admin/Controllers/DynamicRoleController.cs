using Glucosan.Core.Domain;
using Glucosan.Core.ViewModels.ManageUserViewModels;
using Glucosan.Data.Context;
using Glucosan.Web.Authorization.ClaimBasedAuthorization;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DynamicRoleController : Controller
    {
        private readonly UserManager<GLUser> _userManager;
        private readonly GlucosanContext _dbContext;

        public DynamicRoleController(UserManager<GLUser> userManager, GlucosanContext dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> EditUserAccess(string id)
        {
            if (!await _userManager.Users.AnyAsync(u => u.Id == id)) return NotFound();

            var model = await PrepareEditUserAccessViewModelAsync(id);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditUserAccess(EditUserAccessViewModel model)
        {
            if (!await _userManager.Users.AnyAsync(u => u.Id == model.UserId)) return NotFound();

            if (ModelState.IsValid)
            {
                if (!IsEditUserAccessModelValid(model))
                {
                    model = await PrepareEditUserAccessViewModelAsync(model.UserId);
                    ModelState.AddModelError("", "مقدایر دسترسی معتبر نمیباشد، لطفا این صفحه را دوباره باز بکنید.");
                    return View(model);
                }

                await EditUserAccessInternalAsync(model);
                await _userManager.UpdateSecurityStampAsync(await _userManager.FindByIdAsync(model.UserId));
                return RedirectToAction("Index", "ManageUser");
            }

            model = await PrepareEditUserAccessViewModelAsync(model.UserId);
            return View(model);
        }

        #region Helpers

        private async Task<EditUserAccessViewModel> PrepareEditUserAccessViewModelAsync(string userId)
        {
            var userName = await _userManager.Users
                .Where(u => u.Id == userId)
                .Select(u => u.UserName)
                .SingleAsync();

            var userClaimValues = await _dbContext.UserClaims
                .Where(c => c.UserId == userId && c.ClaimType == ClaimStore.UserAccess)
                .Select(c => c.ClaimValue)
                .ToListAsync();

            var model = new EditUserAccessViewModel
            {
                UserId = userId,
                UserName = userName,
                UserClaimValues = AllControllersClaimValues.AllClaimValues
                    .Select(c => new EditUserAccessClaimValuesDto
                    {
                        ClaimValue = c.claimValueEnglish,
                        ClaimValuePersian = c.claimValuePersian,
                        IsSelected = userClaimValues.Contains(c.claimValueEnglish)
                    }).ToList()
            };

            return model;
        }

        private async Task EditUserAccessInternalAsync(EditUserAccessViewModel model)
        {
            var userClaims = await _dbContext.UserClaims
                .Where(c => c.UserId == model.UserId && c.ClaimType == ClaimStore.UserAccess)
                .ToListAsync();

            _dbContext.UserClaims.RemoveRange(userClaims);

            await _dbContext.UserClaims.AddRangeAsync(model.UserClaimValues.Where(c => c.IsSelected)
                 .Select(c => new IdentityUserClaim<string>
                 {
                     UserId = model.UserId,
                     ClaimType = ClaimStore.UserAccess,
                     ClaimValue = c.ClaimValue
                 }));

            await _dbContext.SaveChangesAsync();
        }

        private bool IsEditUserAccessModelValid(EditUserAccessViewModel model)
        {
            return model.UserClaimValues.All(c =>
                AllControllersClaimValues.AllClaimValues.Any(validClaim =>
                    validClaim.claimValueEnglish == c.ClaimValue));
        }

        #endregion
    }
}
