using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims
{
   
    public static class DashbordControllerClaimValues
    {
        public const string DashbordStatistics= nameof(DashbordStatistics);
        public const string DashbordStatisticsPersian = "اطلاعات آماری";

         public const string DashbordStatisticsTickets= nameof(DashbordStatisticsTickets);
        public const string DashbordStatisticsTicketsPersian = "اطلاعات آماری درخواست ها";

         public const string DashbordStatisticsRemit= nameof(DashbordStatisticsRemit);
        public const string DashbordStatisticsRemitPersian = " اطلاعات آماری حواله ها";

         public const string DashbordStatisticsUsers= nameof(DashbordStatisticsUsers);
        public const string DashbordStatisticsUsersPersian = " اطلاعات آماری کاربران";

        public const string DashbordStatisticsChart = nameof(DashbordStatisticsChart);
        public const string DashbordStatisticsChartPersian = " نمودار  ";


        public static readonly ReadOnlyCollection<(string claimValueEnglish, string claimValuePersian)> AllClaimValues;
        static DashbordControllerClaimValues()
        {
            AllClaimValues =
                MvcClaimValuesUtilities.GetPersianAndEnglishClaimValues(typeof(DashbordControllerClaimValues))
                    .ToList()
                    .AsReadOnly();
        }
    }
}
