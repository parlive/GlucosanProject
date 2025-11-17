using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
    public class UnitItem : BaseEntity
    {
        [Display(Name = "عنوان ")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string ItemTitle { get; set; }

        [Display(Name = "تعداد کل")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [Range(1, 1000, ErrorMessage = "مقدار {0} باید بین {1}و{2} باشد")]

        public int ItemCountAll { get; set; }

        public ICollection<TicketUnitItem> TicketUnitItems { get; set; }


        [ForeignKey("UnitId")]
        public virtual Unit Units { get; set; }
        public int? UnitId { get; set; }



        [NotMapped]
        public string ItemTitleCount { get { return ItemTitle + "(" + ItemCountAll+"عدد)"; } }

    }
}