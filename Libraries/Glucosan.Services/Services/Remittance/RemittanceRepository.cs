using Glucosan.Services.Interfaces.Remittance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Glucosan.Data.Context;
using Glucosan.Core.ViewModels.Remittance;

namespace Glucosan.Services.Services.Remittance
{
   
    public class RemittanceRepository : Repository<Core.Domain.Remittance.Remittance>, IRemittanceRepository
    {
        public RemittanceRepository(GlucosanContext context) : base(context)
        {

        }


        public IList<Core.Domain.Remittance.Remittance> GetListByMasterId(int MasterId)
        {
            var result =
                 DbSet
                 .Where(current => current.RemitMasterId == MasterId)
                 .OrderBy(a => a.Number).ToList()
                 ;

            return result;
        }

        public List<RemittanceReportViewModel> GetPrint(int MasterId)
        {
            var result =
                  DbSet
                  .Where(current => current.RemitMasterId == MasterId)
                  .OrderBy(a => a.Number).ToList()
                  ;
            List<RemittanceReportViewModel> lst = new List<RemittanceReportViewModel>();
            foreach (var item in result)
            {
                RemittanceReportViewModel viewModel = new RemittanceReportViewModel();
                viewModel.Id = item.Number;
                viewModel.FullName = item.FirstName + " " + item.LastName;
                viewModel.NationalCode = item.NationalCode;
                viewModel.Code = item.PersonalCode;

                lst.Add(viewModel);

            }

            return lst;
        }
    }
}
