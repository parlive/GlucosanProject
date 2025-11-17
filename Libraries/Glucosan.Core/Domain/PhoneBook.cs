using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
  public  class PhoneBook:BaseEntity
    {
        [ForeignKey("GLUserId")]
        public virtual GLUser GLUsers { get; set; }
        public string GLUserId { get; set; }

        [Display(Name = "نام")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(50, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string  FirstName { get; set; }

        [Display(Name = "نام خانوادگی")]
        [MaxLength(50, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string  LastName { get; set; }

        [Display(Name = "تلفن")]
        [MaxLength(11, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        [RegularExpression(@"^0\d{2}\d{8}$", ErrorMessage = "مقدار {0} صحیح نیست")]
        public string  Phone { get; set; }

        [Display(Name = "فکس")]
        [MaxLength(11, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        [RegularExpression(@"^0\d{2}\d{8}$", ErrorMessage = "مقدار {0} صحیح نیست")]
        public string Fax { get; set; }

        [Display(Name = "موبایل")]
        [MaxLength(11, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        [RegularExpression(@"^09[0123]\d{8}$", ErrorMessage = "مقدار {0} صحیح نیست")]
        public string Mobile { get; set; }

        [Display(Name = "آدرس")]
        [MaxLength(50, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string  Address { get; set; }
    }
}
