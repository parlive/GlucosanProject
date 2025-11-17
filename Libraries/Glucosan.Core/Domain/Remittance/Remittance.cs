using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain.Remittance
{
    public class Remittance : BaseEntity
    {



        [ForeignKey("RemitMasterId")]
        public virtual RemitMaster RemitMasters { get; set; }
        public int RemitMasterId { get; set; }


        [Display(Name = "شماره")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        public int Number { get; set; }

        [Display(Name = "کد پرسنلی ‍‍")]
        public string PersonalCode { get; set; }
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]

        [Display(Name = "نام")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]

        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]

        [Display(Name = "کد ملی")]
        public string NationalCode { get; set; }
        [Display(Name = "وضعیت قرارداد")]
        public string ContractType { get; set; }
        [Display(Name = "واحد سازمانی")]
        public string OrganizationUnit { get; set; }








    }
}
