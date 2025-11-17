using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
   public class Organization:BaseEntity
    {

        [Display(Name = "نام سازمان")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(30, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string OrganizationName { get; set; }

        [Display(Name = "آدرس")]
        [MaxLength(50, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string Address { get; set; }

        [Display(Name = "تلفن")]
        [MaxLength(20, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string Tellephone { get; set; }

        public ICollection<Unit> Units { get; set; }

    }
}
