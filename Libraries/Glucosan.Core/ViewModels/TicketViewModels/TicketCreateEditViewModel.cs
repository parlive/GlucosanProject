using Glucosan.Core.Domain;
using Glucosan.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.TicketViewModels
{
   public class TicketCreateEditViewModel:BaseEntity
    {
        public string SenderGLUserId { get; set; }

        [Display(Name = "واحد ")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public int ReceivedUnitId { get; set; }


        [Display(Name = "متن درخواست")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(2000, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string Body { get; set; }

        [Display(Name = "اولویت")]
        [Required(ErrorMessage = "لطفا یک {0} انتخاب کنید")]
        public TicketPriority TicketPriorities { get; set; }

        [Display(Name = "وضعیت")]
        public TicketStatus TicketStatuses { get; set; }

        //True >> viewed By one User in Unit 
        public bool FlagViewByUnit { get; set; }

        [Display(Name = "نوع درخواست")]
        public List<TicketType> TicketTypes { get; set; }

    }
}
