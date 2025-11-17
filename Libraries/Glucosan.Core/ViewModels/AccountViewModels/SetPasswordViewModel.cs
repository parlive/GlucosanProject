using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.AccountViewModels
{
    public class SetPasswordViewModel
    {


        [Required]
        public string Id { get; set; }

        [Display(Name = "نام کامل")]
        public string FullName { get; set; }

        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        public string OldPassword { get; set; }

        [Display(Name = "گذرواژه جدید")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [StringLength(100, ErrorMessage = " {0} باید بین  {2} و {1} باشد", MinimumLength = 3)]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Display(Name = "تکرار گذرواژه جدید")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [Compare("NewPassword", ErrorMessage = "گذرواژه با تکرار آن منطبق نیست")]
        [DataType(DataType.Password)]

        public string ConfirmPassword { get; set; }

    }
}
