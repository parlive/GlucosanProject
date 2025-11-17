using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Core.Enum
{

    public enum TicketStatus
    {
        [Display(Name = "ثبت اولیه")]
        Submited = 1,

        [Display(Name = "درحال بررسی")]
        Pendding = 2,

        [Display(Name = "تعلیق")]
        Suspended = 3,

        [Display(Name = "انجام")]
        Done = 4,

        [Display(Name = "لغو")]
        Cancel = 5,

        [Display(Name = "بسته")]
        Closed = 6,

        
    }
}
