using Glucosan.Core.ViewModels.TicketViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.ReportsViewModels
{
   

    public class StatisticsViewModel
    {

        public StatisticsViewModel()
        {
             if (TicketStatisticsViewModels == null)
                TicketStatisticsViewModels = new List<TicketStatisticsViewModel>();
        }

        public string AllTicketNumber { get; set; }

        public string LastTicketDate { get; set; }

        public string RemittanceNumber { get; set; }

        public string LastRemittanceDate { get; set; }


        public string UserNumber { get; set; }
        public string UnitNumber { get; set; }

        public List<TicketStatisticsViewModel> TicketStatisticsViewModels { get; set; }
    }
}
