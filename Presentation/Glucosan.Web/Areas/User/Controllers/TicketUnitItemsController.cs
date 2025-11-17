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

namespace Glucosan.Web.Areas.User.Controllers
{
    [Area("User")]
    public class TicketUnitItemsController : Controller
    {
        private readonly IUnitOfWork UOW;
        private readonly IActionContextAccessor _accessor;
        private readonly string IP = "";
        private readonly UserManager<GLUser> _userManager;


        public TicketUnitItemsController(IUnitOfWork unitOfWork, IActionContextAccessor accessor, UserManager<GLUser> userManager)
        {
            _userManager = userManager;
            UOW = unitOfWork;
            _accessor = accessor;
            IP = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();


        }


        // GET: User/TicketUnitItems/Create
        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TicketUnitItem ticketUnitItem)
        {
            ticketUnitItem.AddedDate = DateTime.Now;
            ticketUnitItem.IPAddress = IP;
            ticketUnitItem.ModifiedDate = null;
            if (ModelState.IsValid)
            {
                var unitItem = UOW.IUnitItemRepo.GetById(ticketUnitItem.UnitItemId);
                int compare = unitItem.ItemCountAll - ticketUnitItem.ItemCountUse;
                if (compare >= 0)
                {
                    await UOW.ITicketUnitItemRepo.InsertAsync(ticketUnitItem);
                    unitItem.ItemCountAll -= ticketUnitItem.ItemCountUse;
                    await UOW.IUnitItemRepo.UpdateAsync(unitItem);

                    await UOW.SaveAsync();
                    TempData["NotifyText"] = "تجهیزات شما با موفقیت ثبت شد";
                    TempData["NotifyType"] = "Success";
                }
                else
                {
                    TempData["NotifyText"] = "موجودی انبار تجهیزات کمتر از مقدار درخواستی می باشد";
                    TempData["NotifyType"] = "Error";
                }
                return Redirect("~/User/Tickets/Details/" + ticketUnitItem.TicketId);
                
            }
            return View(ticketUnitItem);
        }

        
        public async Task<IActionResult> Delete(int id)
        {

            var ticketUnitItem = await UOW.ITicketUnitItemRepo.GetByIdAsync(id);
            await UOW.ITicketUnitItemRepo.DeleteAsync(ticketUnitItem);

            var unitItem = UOW.IUnitItemRepo.GetById(ticketUnitItem.UnitItemId);
            unitItem.ItemCountAll += ticketUnitItem.ItemCountUse;
            await UOW.IUnitItemRepo.UpdateAsync(unitItem);

            await UOW.SaveAsync();
            return Redirect("~/User/Tickets/Details/" + ticketUnitItem.TicketId);

        }

        

       
    }
}
