using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
   public class TicketTypeMember:BaseEntity
    {

        [ForeignKey("TicketId")]
        public virtual Ticket Tickets { get; set; }
        public int TicketId { get; set; }

        [ForeignKey("TicketTypeId")]
        public virtual TicketType TicketTypes { get; set; }
        public int TicketTypeId { get; set; }

        [NotMapped]
        public bool Selected { get; set; }


    }
}
