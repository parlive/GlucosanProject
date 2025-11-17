using Glucosan.Core.Domain;
using Glucosan.Core.ViewModels.TicketViewModels;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Glucosan.Web.ViewComponents.TicketChatComponent
{
    public class TicketChatComponent : ViewComponent
    {
        private readonly IUnitOfWork UOW;


        public TicketChatComponent(IUnitOfWork unitOfWork)
        {
            UOW = unitOfWork;

        }

        public async Task<IViewComponentResult> InvokeAsync(int Id)
        {
            var _ticket = UOW.ITicketRepo.GetById(Id);
            TicketChatViewModel viewModel = new TicketChatViewModel()
            {
                TicketStatuses = _ticket.TicketStatuses,
                TicketId = Id,
                TicketMessages = UOW.ITicketMessageRepo.GetListByTicketId(Id),
            };

            return await Task.FromResult((IViewComponentResult)View("TicketChatComponent", viewModel));
        }
    }
}
