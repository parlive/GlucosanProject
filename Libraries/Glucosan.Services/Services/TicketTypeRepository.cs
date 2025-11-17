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
   public class TicketTypeRepository : Repository<TicketType>, ITicketTypeRepository
    {
        public TicketTypeRepository(GlucosanContext context) : base(context)
        {

        }

        public List<TicketType> GetListByUnitId(int UnitId)
        {
                var result =DbSet
                      .Where(current => current.UnitId == UnitId)
                      .ToList();

                return result;
        }
    }
}
