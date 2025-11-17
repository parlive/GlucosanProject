using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Glucosan.Core.Domain;
using Glucosan.Data.Context;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Glucosan.Core.ViewModels.TicketViewModels;

namespace Glucosan.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UnitItemsController : Controller
    {
        private readonly IUnitOfWork UOW;
        private readonly IActionContextAccessor _accessor;
        private readonly string IP = "";
        private readonly UserManager<GLUser> _userManager;

        public UnitItemsController(IUnitOfWork unitOfWork, IActionContextAccessor accessor, UserManager<GLUser> userManager)
        {
            _userManager = userManager;
            UOW = unitOfWork;
            _accessor = accessor;
            IP = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
        }

        // GET: Admin/UnitItems
        public IActionResult Index(int id)
        {
           var unit= UOW.IUnitRepo.GetById(id);
            UnitItemViewModel model = new UnitItemViewModel
            {
                UnitItem = new UnitItem { UnitId = id , Units=unit },
                UnitItemsList = UOW.IUnitItemRepo.GetListByUnitId(id),
            };
            return View(model);
        }

        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( UnitItem unitItem)
        {
            string _userId = _userManager.GetUserId(User);
            unitItem.AddedDate = DateTime.Now;
            unitItem.IPAddress = IP;
            unitItem.ModifiedDate = null;
            if (ModelState.IsValid)
            {
                await UOW.IUnitItemRepo.InsertAsync(unitItem);
                await UOW.SaveAsync();
            }
            return RedirectToAction(nameof(Index), new { id = unitItem.UnitId });

        }

        public async Task<IActionResult> Edit(int id)
        {

            var unitItem = await UOW.IUnitItemRepo.GetByIdAsync(id);
            if (unitItem == null)
            {
                return NotFound();
            }
            return View(unitItem);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UnitItem unitItem)
        {
            if (id != unitItem.Id)
            {
                return NotFound();
            }
            unitItem.ModifiedDate = DateTime.Now;
            unitItem.IPAddress = IP;
            if (ModelState.IsValid)
            {
               
                    await UOW.IUnitItemRepo.UpdateAsync(unitItem);
                    await UOW.SaveAsync();
                
                return RedirectToAction(nameof(Index),new { id= unitItem.UnitId });
            }
            return View(unitItem);
        }

        // GET: Admin/UnitItems/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
           
            var unitItem = await UOW.IUnitItemRepo.GetByIdAsync(id);

            if (unitItem == null)
            {
                return NotFound();
            }

            return View(unitItem);
        }

        // POST: Admin/UnitItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var unitItem = await UOW.IUnitItemRepo.GetByIdAsync(id);
            await UOW.IUnitItemRepo.DeleteAsync(unitItem);
            await UOW.SaveAsync();
            return RedirectToAction(nameof(Index), new { id = unitItem.UnitId });
        }

       
    }
}
