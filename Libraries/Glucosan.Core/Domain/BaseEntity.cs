using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
    public abstract class BaseEntity: object
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name ="شناسه")]
        public int Id { get; set; }

        [Display(Name = "ثبت")]
        public DateTime? AddedDate { get; set; }

        [Display(Name = "آخرین تغییر")]
        public DateTime? ModifiedDate { get; set; }

        [StringLength(100)]
        [Display(Name = "آدرس IP")]
        public string IPAddress { get; set; }
    }


}


