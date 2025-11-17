using Glucosan.Core.Domain;
using Glucosan.Core.ViewModels.TicketViewModels;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.ViewComponents.TicketUnitItemComponent
{
    public class TicketUnitItemComponent : ViewComponent
    {
        private readonly IUnitOfWork UOW;

        public TicketUnitItemComponent(IUnitOfWork unitOfWork)
        {
            UOW = unitOfWork;
        }

        public async Task<IViewComponentResult> InvokeAsync(int Id)
        {
            var ticket = UOW.ITicketRepo.GetById(Id);
            TicketUnitItemViewModel viewModel = new TicketUnitItemViewModel()
            {
               TicketUnitItem=new TicketUnitItem { TicketId=Id, Tickets= ticket },
               TicketUnitItemList= UOW.ITicketUnitItemRepo.GetListByTicketId(Id)
            };
            ViewData["UnitItemId"] = new SelectList(UOW.IUnitItemRepo.GetListByUnitId(ticket.ReceivedUnitId), "Id", "ItemTitleCount");

            return await Task.FromResult((IViewComponentResult)View("TicketUnitItemComponent", viewModel));
        }
    }
}