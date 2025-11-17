using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Core.Enum
{
    public enum TicketPriority
    {
        [Display(Name = "بالا")]
        High = 1,
        [Display(Name = "متوسط")]
        Medium = 2,
        [Display(Name = "پایین")]
        Low = 3
    }
}
