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
  public  class TicketTypeMemberRepository : Repository<TicketTypeMember>, ITicketTypeMemberRepository
    {
        public TicketTypeMemberRepository(GlucosanContext context) : base(context)
        {

        }

        public bool AddRange(List<TicketTypeMember> entity)
        {

            if (entity == null)
            {
                //throw new System.ArgumentNullException(paramName: nameof(entity));
                return false;
            }
            DbSet.AddRange(entity);
                return true;
        }

        public List<TicketTypeMember> GetListByTicketId(int TicketId)
        {
            var result =
                 DbSet
                  .Include(a => a.TicketTypes)
                .Where(a => a.TicketId == TicketId).ToList();
            ;

            return result;
        }

        public bool RemoveRangeByTicketId(int TicketId)
        {
            var RemoveList = DbSet.Where(a => a.TicketId == TicketId).ToList();
            try
            {
                DbSet.RemoveRange(RemoveList);
                return true;
            }
            catch { return false; }
        }
    }
}
