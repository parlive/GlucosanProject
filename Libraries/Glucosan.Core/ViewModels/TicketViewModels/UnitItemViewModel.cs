using Glucosan.Core.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.TicketViewModels
{
    public class UnitItemViewModel
    {
        public UnitItemViewModel()
        {
            if (UnitItemsList == null)
                UnitItemsList = new List<UnitItem>();
        }
        public UnitItem UnitItem { get; set; }
        public List<UnitItem> UnitItemsList { get; set; }
    }
}
