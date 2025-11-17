using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
   public class Unit:BaseEntity
    {
        [Display(Name = "نام واحد")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(100, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string UnitName { get; set; }
        
        
        public bool EnableReceiveTicket { get; set; }



        public ICollection<GLUser> AppUsers { get; set; }
        public ICollection<Ticket> Tickets { get; set; }
        public ICollection<TicketType> TicketTypes { get; set; }


        [ForeignKey("OrganizationID")]
        public virtual Organization Organization { get; set; }
        [Display(Name = "سازمان")]
        public int OrganizationID { get; set; }
    }
}
