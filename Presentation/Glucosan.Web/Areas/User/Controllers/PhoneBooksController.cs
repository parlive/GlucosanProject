using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Glucosan.Core.Domain;
using Glucosan.Data.Context;
using Glucosan.Common.Paging;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.Attributes;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims;

namespace Glucosan.Web.Areas.User.Controllers
{
    [Area("User")]
    public class PhoneBooksController : Controller
    {
        private readonly IUnitOfWork UOW;
        private readonly IActionContextAccessor _accessor;
        private readonly string IP = "";
        private readonly UserManager<GLUser> _userManager;

        public PhoneBooksController( IUnitOfWork unitOfWork, IActionContextAccessor accessor, UserManager<GLUser> userManager)
        {
            _userManager = userManager;
            UOW = unitOfWork;
            _accessor = accessor;
            IP = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();


        }

        [ClaimBasedAuthorization(PhoneBookControllerClaimValues.PhoneBookIndex)]
        public async Task<IActionResult> Index(string sortOrder,
            string currentFilter,
            string searchString,
            int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["FNameSortParm"] = sortOrder == "FName" ? "FName_desc" : "FName";
            ViewData["LNameSortParm"] = sortOrder == "LName" ? "LName_desc" : "LName";
            ViewData["TellSortParm"] = sortOrder == "Tell" ? "Tell_desc" : "Tell";
            ViewData["FaxSortParm"] = sortOrder == "Fax" ? "Fax_desc" : "Fax";
            ViewData["MobileSortParm"] = sortOrder == "Mobile" ? "Mobile_desc" : "Mobile";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;
            string _userId = _userManager.GetUserId(User);

            IQueryable<PhoneBook> PhoneBookList = UOW.IPhoneBookRepo.GetAllByUserQueryable(_userId).OrderBy(a=>a.LastName).OrderBy(a=>a.FirstName);
            

            if (!String.IsNullOrEmpty(searchString))
            {
                PhoneBookList = PhoneBookList.Where(s => s.FirstName.Contains(searchString)
                                               || s.LastName.Contains(searchString)
                                               || s.Phone.Contains(searchString)
                                               || s.Fax.Contains(searchString)
                                               || s.Mobile.Contains(searchString)
                                               || s.Address.Contains(searchString)
                                               );
            }
            PhoneBookList = sortOrder switch
            {

                "FName_desc" => PhoneBookList.OrderByDescending(s => s.FirstName),
                "FName" => PhoneBookList.OrderBy(s => s.FirstName),

                "LName_desc" => PhoneBookList.OrderByDescending(s => s.LastName),
                "LName" => PhoneBookList.OrderBy(s => s.LastName),

                "Tell_desc" => PhoneBookList.OrderByDescending(s => s.Phone),
                "Tell" => PhoneBookList.OrderBy(s => s.Phone),

                "Fax_desc" => PhoneBookList.OrderByDescending(s => s.Fax),
                "Fax" => PhoneBookList.OrderBy(s => s.Fax),

                "Mobile_desc" => PhoneBookList.OrderByDescending(s => s.Mobile),
                "Mobile" => PhoneBookList.OrderBy(s => s.Mobile),

                _ => PhoneBookList.OrderByDescending(s => s.AddedDate),
            };
            int pageSize = 8;
            ViewData["PageTitle"] = " دفترچه تلفن";

            return View(await PaginatedList<PhoneBook>.CreateAsync(PhoneBookList.AsNoTracking(), pageNumber ?? 1, pageSize));

        }



        [ClaimBasedAuthorization(PhoneBookControllerClaimValues.PhoneBookIndex)]
        public IActionResult Create()
        {
            ViewData["PageTitle"] = " ثبت اطلاعات";

            return View();
        }

        [ClaimBasedAuthorization(PhoneBookControllerClaimValues.PhoneBookIndex)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( PhoneBook phoneBook)
        {
            string _userId = _userManager.GetUserId(User);
            phoneBook.GLUserId = _userId;
            phoneBook.AddedDate = DateTime.Now;
            phoneBook.IPAddress = IP;
            phoneBook.ModifiedDate = null;
            if (ModelState.IsValid)
            {
                await UOW.IPhoneBookRepo.InsertAsync(phoneBook);
                await UOW.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PageTitle"] = " ثبت اطلاعات";

            return View(phoneBook);
        }

        
        [ClaimBasedAuthorization(PhoneBookControllerClaimValues.PhoneBookEdit)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phoneBook = await UOW.IPhoneBookRepo.GetByIdAsync((int)id);
            if (phoneBook == null)
            {
                return NotFound();
            }
            ViewData["PageTitle"] = " ویرایش اطلاعات";

            return View(phoneBook);
        }

        [ClaimBasedAuthorization(PhoneBookControllerClaimValues.PhoneBookEdit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PhoneBook phoneBook)
        {
            if (id != phoneBook.Id)
            {
                return NotFound();
            }
            string _userId = _userManager.GetUserId(User);
            phoneBook.GLUserId = _userId;
            phoneBook.ModifiedDate = DateTime.Now;
            phoneBook.IPAddress = IP;
            if (ModelState.IsValid)
            {
                try
                {
                    await UOW.IPhoneBookRepo.UpdateAsync(phoneBook);
                    await UOW.SaveAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                   
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["PageTitle"] = " ویرایش اطلاعات";
            return View(phoneBook);
        }

        [ClaimBasedAuthorization(PhoneBookControllerClaimValues.PhoneBookRemove)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phoneBook = await UOW.IPhoneBookRepo.GetByIdAsync((int)id);
            if (phoneBook == null)
            {
                return NotFound();
            }
            ViewData["PageTitle"] = " حذف اطلاعات";

            return View(phoneBook);
        }

        [ClaimBasedAuthorization(PhoneBookControllerClaimValues.PhoneBookRemove)]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var phoneBook = await UOW.IPhoneBookRepo.GetByIdAsync((int)id);
            await UOW.IPhoneBookRepo.DeleteAsync(phoneBook);
            await UOW.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

      
    }
}
