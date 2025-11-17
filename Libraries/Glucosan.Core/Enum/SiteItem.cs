using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Enum
{
   public enum SiteItem
    {
        [Display(Name = "سیستم ارسال پیام")]
        Ticketing = 1, 
        [Display(Name = "دفترچه تلفن")]
        Phonebook = 2,
    }
}
