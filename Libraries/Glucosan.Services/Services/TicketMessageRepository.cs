using Glucosan.Core.Domain;
using Glucosan.Core.Enum;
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
   public class TicketMessageRepository: Repository<TicketMessage>, ITicketMessageRepository
    {
        public TicketMessageRepository(GlucosanContext context) : base(context)
        {

        }

        public List<TicketMessage> GetListByTicketId(int Ticketid)
        {
            var result =
                 DbSet
                  .Include(t => t.Tickets)
                  .Include(t => t.TicketMessageGLUsers)
                  .Where(current => current.TicketId == Ticketid)
                  .ToList()
                 ;

            return result;
        }
        public TicketMessage GetByTicketId(int Ticketid)
        {
            var result =
                 DbSet
                  .Include(t => t.Tickets)
                  .Include(t => t.TicketMessageGLUsers)
                  .FirstOrDefault(m => m.TicketId == Ticketid);
            ;

            return result;
        }

        public TicketMessage GetLastStatusByTicketId(int ticketId, TicketStatus ticketStatus,string userId)
        {
            var result =
                DbSet
                 .Where(current => current.TicketId == ticketId)
                 .Where(current => current.TicketStatuses == ticketStatus)
                 .OrderByDescending(current => current.AddedDate)
                 .FirstOrDefault()
                ;

            return result;
        }
    }
}
