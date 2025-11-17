using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Enum
{
    public enum TicketMessageType
    {
        [Display(Name = "فرستنده")]
        Sender = 1,

        [Display(Name = "گیرنده")]
        Receiver = 2,

        [Display(Name = "تغییر وضعیت به وسیله فرستنده")]
        ChangeBySender = 3,

        [Display(Name = "تغییر وضعیت به وسیله گیرنده")]
        ChangeByReceiver = 4,




    }
}
