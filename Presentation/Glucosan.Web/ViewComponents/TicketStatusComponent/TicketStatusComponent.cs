using Glucosan.Common.Extensions;
using Glucosan.Core.Domain;
using Glucosan.Core.Enum;
using Glucosan.Core.ViewModels.TicketViewModels;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Glucosan.Web.ViewComponents.TicketsComponent
{
    public class TicketStatusComponent : ViewComponent
    {
        private readonly UserManager<GLUser> _userManager;
        private readonly IUnitOfWork UOW;


        public TicketStatusComponent(IUnitOfWork unitOfWork, UserManager<GLUser> userManager)
        {
            UOW = unitOfWork;
            _userManager = userManager;


        }
     

        public async Task<IViewComponentResult> InvokeAsync(int Id)
        {
            var _ticket = UOW.ITicketRepo.FindById(Id);
            

            var user = await _userManager.FindByIdAsync(_userManager.GetUserId((ClaimsPrincipal)User));

            bool _UserCanCancel = false;
            bool _UserCanBackFromCancel = false;

            if ((User.IsInRole("Admin")) || ((user.UnitID != _ticket.SenderGLUsers.UnitID) &&(user.Id != _ticket.SenderGLUserId) && (user.UnitID == _ticket.ReceivedUnitId)))
            {
                //can cancel Receive Tickets any time in (Inbox & MyAnswer) Pages
                _UserCanCancel = true;
                _UserCanBackFromCancel = true;
            }
            else
            {
                if ((_ticket.TicketStatuses==TicketStatus.Submited) &&(TimeSpanExtensions.CheckDuration(_ticket.AddedDate, 1)))
                    _UserCanCancel = true;
                else
                    _UserCanCancel = false;
                var last = UOW.ITicketMessageRepo.GetLastStatusByTicketId(Id, TicketStatus.Cancel,user.Id);
                    if (last != null)
                    {
                        DateTime? lastCancelDateTime = last.AddedDate;
                        if ((_ticket.TicketStatuses == TicketStatus.Cancel) && (user.Id == _ticket.SenderGLUserId) && (TimeSpanExtensions.CheckDuration(lastCancelDateTime, 1)))
                            _UserCanBackFromCancel = true;
                        else
                            _UserCanBackFromCancel = false;
                    }
                    else
                        _UserCanBackFromCancel = false;


            }


            TicketStatusViewModel model = new TicketStatusViewModel()
            {
                TicketId = _ticket.Id,
                ReceivedUnitId=_ticket.ReceivedUnitId,
                SenderGLUserId=_ticket.SenderGLUserId,
                SenderUnitID= _ticket.SenderGLUsers.UnitID,
                TicketStatuses = _ticket.TicketStatuses,
                UserRole = User.IsInRole("Admin") ? "Admin" : "User",
                LoginUserUnitId = user.UnitID,
                LoginUserId= user.Id,
                AddedDate = (DateTime)_ticket.AddedDate,
                UserCanBackFromCancel= _UserCanBackFromCancel,
                UserCanCancel= _UserCanCancel
            };



            return await Task.FromResult((IViewComponentResult)View("TicketStatusComponent", model));
        }
    }
}
