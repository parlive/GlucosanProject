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
   public class TicketChatViewModel
    {
        public TicketChatViewModel()
        {

            if (TicketMessages == null)
                TicketMessages = new List<TicketMessage>();
        }
        public int TicketId { get; set; }
        
        [Display(Name = "پاسخ")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(2000, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string TextMessage { get; set; }
        public List<TicketMessage> TicketMessages { get; set; }

        public TicketStatus TicketStatuses { get; set; }

    }
}
