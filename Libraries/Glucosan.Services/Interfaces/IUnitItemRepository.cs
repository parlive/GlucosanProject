using Glucosan.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Services.Interfaces
{
   
    public interface IUnitItemRepository : IRepository<UnitItem>
    {

        int GetCountAll();
        int GetCountByUnitId(int unitId);

        List<UnitItem> GetListByUnitId(int UnitId);

    }
}
