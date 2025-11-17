using Glucosan.Core.Domain;
using Glucosan.Data.Context;
using Glucosan.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Services
{
   
    public class UnitItemRepository : Repository<UnitItem>, IUnitItemRepository
    {
        public UnitItemRepository(GlucosanContext context) : base(context)
        {

        }

        public int GetCountAll()
        {
            var result =
                DbSet
                .Count()
                ;

            return result;
        }

        public int GetCountByUnitId(int unitId)
        {
            var result =
                 DbSet
                 .Where(a=>a.UnitId== unitId)
                 .Count()
                 ;

            return result;
        }

        public List<UnitItem> GetListByUnitId(int UnitId)
        {
            var result =
                DbSet
                 .Include(u => u.Units)
                 .Where(a => a.UnitId == UnitId)
                 .OrderBy(a => a.ItemTitle)
                 .ToList()
            ;

            return result;
        }
    }
}
