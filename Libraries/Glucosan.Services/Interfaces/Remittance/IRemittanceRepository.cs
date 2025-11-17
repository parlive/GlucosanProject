using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Glucosan.Core.Domain.Remittance;

namespace Glucosan.Services.Interfaces.Remittance
{
  
    public interface IRemittanceRepository : IRepository<Core.Domain.Remittance.Remittance>
    {

        public IList<Core.Domain.Remittance.Remittance> GetListByMasterId(int MasterId);
        public List<Core.ViewModels.Remittance.RemittanceReportViewModel> GetPrint(int MasterId);

    }
}
