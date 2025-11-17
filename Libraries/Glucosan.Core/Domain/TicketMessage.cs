using Glucosan.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
   public class TicketMessage : BaseEntity
    {
        [ForeignKey("TicketMessageGLUserId")]
        public virtual GLUser TicketMessageGLUsers { get; set; }
        public string TicketMessageGLUserId { get; set; }

        [ForeignKey("TicketId")]
        public virtual Ticket Tickets { get; set; }
        public int TicketId { get; set; }

        
        [Display(Name = "پاسخ")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(2000, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string TextMessage { get; set; }

        [Display(Name = "اولویت")]
        public TicketMessageType TicketMessageTypes { get; set; }


        //True >> Answer viewed By User Sender 
        public bool FlagViewed { get; set; }


        [Display(Name = "وضعیت")]
        public TicketStatus TicketStatuses { get; set; }
    }
}
