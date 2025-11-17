using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims
{
    public class BascoolControllerClaimValues
    {

        public const string Bascool = nameof(Bascool);
        public const string BascoolPersian = "باسکول";

       

        public static readonly ReadOnlyCollection<(string claimValueEnglish, string claimValuePersian)> AllClaimValues;
        static BascoolControllerClaimValues()
        {
            AllClaimValues =
                MvcClaimValuesUtilities.GetPersianAndEnglishClaimValues(typeof(BascoolControllerClaimValues))
                    .ToList()
                    .AsReadOnly();
        }
    }
}
