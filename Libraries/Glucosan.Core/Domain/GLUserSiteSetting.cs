using Glucosan.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Core.Domain
{
    public class GLUserSiteSetting : BaseEntity
    {

        public SiteItem SiteItems { get; set; }

        [ForeignKey("GLUserId")]
        public virtual GLUser GLUsers { get; set; }
        public string GLUserId { get; set; }



    }
}