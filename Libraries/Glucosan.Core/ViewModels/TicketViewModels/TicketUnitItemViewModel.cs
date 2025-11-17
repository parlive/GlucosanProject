using Glucosan.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.TicketViewModels
{
  public  class TicketUnitItemViewModel
    {

        public TicketUnitItemViewModel()
        {
            if (TicketUnitItemList == null)
                TicketUnitItemList = new List<TicketUnitItem>();
        }
        public TicketUnitItem TicketUnitItem { get; set; }
        public List<TicketUnitItem> TicketUnitItemList { get; set; }

    }
}
