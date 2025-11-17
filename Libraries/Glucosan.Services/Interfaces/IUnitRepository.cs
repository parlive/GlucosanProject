using Glucosan.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
    public interface IUnitRepository : IRepository<Unit>
    {

        int GetCountAll();

        List<Unit> GetAllEnableReceiveTicket(int unitID);

       

    }
}
