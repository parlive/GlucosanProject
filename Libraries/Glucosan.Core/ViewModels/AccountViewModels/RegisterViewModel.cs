using Glucosan.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.AccountViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "نام سازمان")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public int OrganizationID { get; set; }

        [Display(Name = "نام واحد")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public int UnitID { get; set; }

        [Display(Name = "سمت")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public UserDegree UserDegrees { get; set; }

        [Display(Name = "نام کامل")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(100, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string FullName { get; set; }

        [Display(Name = "موبایل")]
        [MaxLength(11, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        [RegularExpression(@"^09[0123]\d{8}$", ErrorMessage = "مقدار {0} صحیح نیست")]
        public string Mobile { get; set; }

        [Display(Name = "تلفن داخلی")]
        [Range(0, 500, ErrorMessage = "مقدار {0} باید بیش تر از {1} و کمتر از {2} باشد")]
        public int? InternalTell { get; set; }


        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public string UserName { get; set; }


        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [EmailAddress(ErrorMessage = "مقدار {0} نامعتبر است")]
        public string Email { get; set; }

        [Display(Name = "گذرواژه")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]

        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "تکرار گذرواژه")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [Compare(nameof(Password), ErrorMessage = "مقدار {0} نامعتبر است")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
