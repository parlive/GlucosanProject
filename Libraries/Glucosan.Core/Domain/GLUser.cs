using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Glucosan.Core.Enum;
using Microsoft.AspNetCore.Identity;

namespace Glucosan.Core.Domain
{
    // Add profile data for application users by adding properties to the AppUser class
    public class GLUser : IdentityUser
    {
        [Display(Name = "نام کاربر ")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(100, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string FullName { get; set; }

        [Display(Name = "تصویر پروفایل")]
        [MaxLength(300, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string ProfilePictureUrl { get; set; } = "/images/empty-profile.png";

        public UserDegree UserDegrees { get; set; }

        [Display(Name = "موبایل")]
        [MaxLength(11, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        [RegularExpression(@"^09[0123]\d{8}$", ErrorMessage = "مقدار {0} صحیح نیست")]
        public string Mobile { get; set; }

        [Display(Name = "تلفن داخلی")]
        [Range(0, 500, ErrorMessage = "مقدار {0} باید بیش تر از {1} و کمتر از {2} باشد")]
        public int? InternalTell { get; set; }

        public ICollection<Ticket> Tickets { get; set; }
        public ICollection<GLUserSiteSetting> GLUserSiteSettings { get; set; }
        public ICollection<PhoneBook> PhoneBooks { get; set; }

        [ForeignKey("UnitID")]
        public virtual Unit Unit { get; set; }
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public int UnitID { get; set; }



    }
}
