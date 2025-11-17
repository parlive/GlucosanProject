using Glucosan.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.TicketViewModels
{
   public class TicketStatusViewModel
    {
        public int TicketId { get; set; }

        [Display(Name = "ثبت")]
        public DateTime AddedDate { get; set; }

        [Display(Name = "وضعیت")]
        public TicketStatus TicketStatuses { get; set; }


        public string UserRole { get; set; }

        [Display(Name = "توضیح")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string TicketMsg { get; set; }
        public string SenderGLUserId { get; set; }
        public string LoginUserId { get; set; }
        public int SenderUnitID { get; set; }
        public int LoginUserUnitId { get; set; }
        public int ReceivedUnitId { get; set; }

        public bool UserCanCancel { get; set; }
        public bool UserCanBackFromCancel { get; set; }


    }
}
