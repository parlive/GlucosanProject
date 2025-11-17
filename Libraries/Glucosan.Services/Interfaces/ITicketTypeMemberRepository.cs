using Glucosan.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
   public interface ITicketTypeMemberRepository : IRepository<TicketTypeMember>
    {
        bool AddRange(List<TicketTypeMember> TicketTypeMember);

        List<TicketTypeMember> GetListByTicketId(int TicketId);

        bool RemoveRangeByTicketId(int TicketId);
    }
}
