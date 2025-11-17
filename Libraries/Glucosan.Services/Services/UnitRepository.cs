using Glucosan.Core.Domain;
using Glucosan.Data.Context;
using Glucosan.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Services
{
  
    public class UnitRepository : Repository<Core.Domain.Unit>, IUnitRepository
    {
        public UnitRepository(GlucosanContext context) : base(context)
        {

        }

        public List<Unit> GetAllEnableReceiveTicket(int unitID)
        {
            var result = DbSet
                    .Where(current => current.Id!= unitID)
                    .Where(current => current.EnableReceiveTicket)
                    .OrderBy(current => current.UnitName)
                    .ToList();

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

    }
}
