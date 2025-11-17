using Glucosan.Core.Enum.Remittance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain.Remittance
{
   public class RemitMaster : BaseEntity
    {
        [ForeignKey("GLUserId")]
        public virtual GLUser GLUsers { get; set; }
        public string GLUserId { get; set; }

        [Display(Name = "نوع حواله")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public RemittanceType RemittanceTypes { get; set; }

        [Display(Name = "مقدار حواله")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public string Quantity { get; set; }


        [Display(Name = "تاریخ حواله")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public DateTime? RemitDate { get; set; }

        [NotMapped]
        public string FARemitDate { get; set; }


        public virtual ICollection<Remittance> Remittances { get; set; }
    }
}
