using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.AccountViewModels
{
    public class ChangePasswordViewModel
    {

        [Display(Name = "گذرواژه")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Display(Name = "گذرواژه جدید")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [StringLength(100, ErrorMessage = " {0} باید بین  {2} و {1} باشد", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Display(Name = "تکرار گذرواژه جدید")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "گذرواژه با تکرار آن منطبق نیست")]
        public string ConfirmPassword { get; set; }

        public string StatusMessage { get; set; }
    }
}
