using Glucosan.Core.Domain;
using Glucosan.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
   public interface ITicketMessageRepository :  IRepository<TicketMessage>
    {

        TicketMessage GetByTicketId(int Ticketid);
        TicketMessage GetLastStatusByTicketId(int ticketId,TicketStatus ticketStatus,string UserId);
        List<TicketMessage> GetListByTicketId(int Ticketid);
    }
}
