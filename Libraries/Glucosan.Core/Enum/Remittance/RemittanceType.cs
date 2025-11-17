using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Enum.Remittance
{
    
    public enum RemittanceType
    {
        [Display(Name = "حواله گوشت")]
        Meat = 1,
        [Display(Name = "حواله مرغ")]
        Chicken = 2,
    }
}
