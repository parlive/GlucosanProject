using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces.Remittance
{
   
    public interface IRemitMasterRepository : IRepository<Core.Domain.Remittance.RemitMaster>
    {

       public IQueryable<Core.Domain.Remittance.RemitMaster> GetAllListIncludeUser();

        int GetCountAll();
        DateTime GetLastDateTime();

    }
}
