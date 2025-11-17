using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
  public  class TicketUnitItem : BaseEntity
    {

        [ForeignKey("TicketId")]
        public virtual Ticket Tickets { get; set; }
        public int TicketId { get; set; }

        [ForeignKey("UnitItemId")]
        public virtual UnitItem UnitItem { get; set; }
        
        [Display(Name = " تجهیزات")]
        public int UnitItemId { get; set; }

        [Display(Name = "تعداد مصرف")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [Range(1, 1000, ErrorMessage = "مقدار {0} باید بین {1}و{2} باشد")]
        public int ItemCountUse { get; set; }


    }
}
