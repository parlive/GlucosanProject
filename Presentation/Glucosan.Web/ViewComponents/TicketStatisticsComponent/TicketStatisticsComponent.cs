using Glucosan.Core.Domain;
using Glucosan.Core.Enum;
using Glucosan.Core.ViewModels.ReportsViewModels;
using Glucosan.Core.ViewModels.TicketViewModels;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.ViewComponents.TicketStatisticsComponent
{
    public class TicketStatisticsComponent : ViewComponent
    {
        private readonly UserManager<GLUser> _userManager;
        private readonly IUnitOfWork UOW;


        public TicketStatisticsComponent(IUnitOfWork unitOfWork, UserManager<GLUser> userManager)
        {
            UOW = unitOfWork;
            _userManager = userManager;


        }


        public async Task<IViewComponentResult> InvokeAsync(int Id)
        {
           

            var values = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>();
            double AllCount = UOW.ITicketRepo.GetCountAll();
            double PercentFromAll=0 ;
            double TicketStatusCount = 0;

            List<TicketStatisticsViewModel> VMList = new List<TicketStatisticsViewModel>();
            foreach (var item in values)
            {
                TicketStatusCount = UOW.ITicketRepo.GetCountByStatuse(item);

                PercentFromAll =Math.Round((TicketStatusCount / AllCount) * 100,1);

                TicketStatisticsViewModel viewModel = new TicketStatisticsViewModel()
                {
                    TicketStatuses = item,
                    Number = TicketStatusCount.ToString(),
                    Percent = PercentFromAll.ToString(),
                };

                VMList.Add(viewModel);
                

            }

            StatisticsViewModel model = new StatisticsViewModel()
            {
                AllTicketNumber = AllCount.ToString(),
                LastTicketDate =Common.Extensions.DateTimeExtensions.ToPersianDateTime(UOW.ITicketRepo.GetLastDateTime()),
                LastRemittanceDate = Common.Extensions.DateTimeExtensions.ToPersianDateTime(UOW.IRemitMasterRepo.GetLastDateTime()),
                RemittanceNumber = UOW.IRemitMasterRepo.GetCountAll().ToString(),
                UserNumber = _userManager.Users.Count().ToString(),
                UnitNumber=UOW.IUnitRepo.GetCountAll().ToString(),            
                TicketStatisticsViewModels= VMList
            };



            return await Task.FromResult((IViewComponentResult)View("TicketStatisticsComponent", model));
        }
    }
}
