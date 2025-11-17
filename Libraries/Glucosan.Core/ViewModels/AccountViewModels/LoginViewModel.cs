using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Core.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {

        [Display(Name = "نام کاربر")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public string UserName { get; set; }

        [Display(Name = "گذرواژه")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public string Password { get; set; }

        [Display(Name = "به خاطر بسپار")]
        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }

    }
}
