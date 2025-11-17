using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Enum
{
    public enum UserDegree
    {
        [Display(Name = "مدیر سیستم")]
        Admin = 0, 
        [Display(Name = "کارمند")]
        Employee = 1,
        [Display(Name = "کارشناس")]
        Expert = 2,
        [Display(Name = "رئیس")]
        Boss = 3,
        [Display(Name = "مدیر")]
        Manager = 4, 
        [Display(Name = "سرپرست")]
        Supervisor= 5,
    }
}
