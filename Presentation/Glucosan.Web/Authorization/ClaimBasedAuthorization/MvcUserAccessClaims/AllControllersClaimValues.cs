using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims
{
    public static class AllControllersClaimValues
    {
        public static readonly ReadOnlyCollection<(string claimValueEnglish, string claimValuePersian)> AllClaimValues;

        static AllControllersClaimValues()
        {
            var allClaimValues = new List<(string claimValueEnglish, string claimValuePersian)>();
            
            allClaimValues.AddRange(PhoneBookControllerClaimValues.AllClaimValues);
            allClaimValues.AddRange(RemitControllerClaimValues.AllClaimValues);
            allClaimValues.AddRange(TicketControllerClaimValues.AllClaimValues);
            allClaimValues.AddRange(DashbordControllerClaimValues.AllClaimValues);
            allClaimValues.AddRange(BascoolControllerClaimValues.AllClaimValues);

            AllClaimValues = allClaimValues.AsReadOnly();
        }
    }
}
