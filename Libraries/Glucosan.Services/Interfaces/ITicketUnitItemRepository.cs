using Glucosan.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
   
    public interface ITicketUnitItemRepository : IRepository<TicketUnitItem>
    {

        int GetCountAll();
        int GetCountByTicketId(int ticketId);

        List<TicketUnitItem> GetListByTicketId(int ticketId);

    }
}
