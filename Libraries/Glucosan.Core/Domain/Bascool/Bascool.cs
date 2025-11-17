using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain.Bascool
{
    public class Bascool : BaseEntity
    {
        [ForeignKey("GLUserId")]
        public virtual GLUser GLUsers { get; set; }
        public string GLUserId { get; set; }

        [Display(Name = "عنوان کالا")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public string ArticleName { get; set; }

        [Display(Name = "نام راننده")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public string DriverName { get; set; }

        [Display(Name = "شماره ماشین")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public string VehicleNumber { get; set; }
       
        [Display(Name = "وزن")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public float Weight { get; set; }

        [Display(Name = "توضیحات")]
        public string Description { get; set; }
    }
}
