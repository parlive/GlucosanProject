using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims
{
    public static class PhoneBookControllerClaimValues
    {
        public const string PhoneBookIndex = nameof(PhoneBookIndex);
        public const string PhoneBookIndexPersian = " دفترچه تلفن";

        public const string PhoneBookEdit = nameof(PhoneBookEdit);
        public const string PhoneBookEditPersian = "ویرایش دفترچه تلفن";

        public const string PhoneBookRemove = nameof(PhoneBookRemove);
        public const string PhoneBookRemovePersian = "حذف دفترچه تلفن";

        public static readonly ReadOnlyCollection<(string claimValueEnglish, string claimValuePersian)> AllClaimValues;
        static PhoneBookControllerClaimValues()
        {
            AllClaimValues =
                MvcClaimValuesUtilities.GetPersianAndEnglishClaimValues(typeof(PhoneBookControllerClaimValues))
                    .ToList()
                    .AsReadOnly();
        }
    }
}
