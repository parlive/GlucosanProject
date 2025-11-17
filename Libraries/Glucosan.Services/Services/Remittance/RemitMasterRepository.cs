using Glucosan.Core.Domain.Remittance;
using Glucosan.Data.Context;
using Glucosan.Services.Interfaces.Remittance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Services.Remittance
{
   
    public class RemitMasterRepository : Repository<Core.Domain.Remittance.RemitMaster>, IRemitMasterRepository
    {
        public RemitMasterRepository(GlucosanContext context) : base(context)
        {

        }

        public IQueryable<RemitMaster> GetAllListIncludeUser()
        {
            var result =
                 DbSet
                 .Include(current => current.GLUsers)
                 .OrderByDescending(a => a.RemitDate)
                 ;

            return result;
        }
        public int GetCountAll()
        {
            var result =
                DbSet
                .Count()
                ;

            return result;
        }

        public DateTime GetLastDateTime()
        {
            var result =
                DbSet
                .Max(a => a.AddedDate)
                ;

            return (DateTime)result;
        }
    }
}
