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
    
    public class TicketUnitItemRepository : Repository<TicketUnitItem>, ITicketUnitItemRepository
    {
        public TicketUnitItemRepository(GlucosanContext context) : base(context)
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

        public int GetCountByTicketId(int ticketId)
        {
            var result =
               DbSet
               .Where(a => a.TicketId == ticketId)
               .Count()
               ;
            return result;

        }

        public List<TicketUnitItem> GetListByTicketId(int ticketId)
        {
            var result =
              DbSet
              .Include(a => a.Tickets)
              .Where(a => a.TicketId == ticketId)
              .OrderBy(a=>a.UnitItem.ItemTitle)
              .ToList()
              ;
            return result;
        }
    }
}

