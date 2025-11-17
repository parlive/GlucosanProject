using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
   public class TicketType:BaseEntity
    {
        [Display(Name = "نوع درخواست")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string TypeTitle { get; set; }
        public ICollection<TicketTypeMember> TicketTypeMembers { get; set; }


        [ForeignKey("UnitId")]
        public virtual Unit Units { get; set; }
        public int? UnitId { get; set; }


        [NotMapped]
        public bool Selected { get; set; }

    }
}
