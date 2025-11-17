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
    /// <summary>
    /// 
    /// </summary>
   public class Ticket: BaseEntity
    {

        [ForeignKey("SenderGLUserId")]
        public virtual GLUser SenderGLUsers { get; set; }
        public string SenderGLUserId { get; set; }

        [ForeignKey("ReceivedUnitId")]
        public virtual Unit ReceivedUnits { get; set; }
        public int ReceivedUnitId { get; set; }

        
        [Display(Name = "متن درخواست")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(2000, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string Body { get; set; }


        [Display(Name = "اولویت")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public TicketPriority TicketPriorities { get; set; }

       

        public ICollection<TicketTypeMember> TicketTypeMembers { get; set; }


        [Display(Name = "وضعیت")]
        public TicketStatus TicketStatuses { get; set; }

        //True >> viewed By one User in Unit 
        public bool FlagViewByUnit { get; set; }

        public ICollection<TicketMessage> TicketMessages { get; set; }







    }

   
}
