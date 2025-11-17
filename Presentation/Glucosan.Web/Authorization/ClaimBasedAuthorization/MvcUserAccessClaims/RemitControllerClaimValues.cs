using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims
{
    public static class RemitControllerClaimValues
    {
        public const string RemitIndex = nameof(RemitIndex);
        public const string RemitIndexPersian = "حواله ها";

        public const string RemitCreate = nameof(RemitCreate);
        public const string RemitCreatePersian = "ثبت حواله ها";

         public const string RemitEdit = nameof(RemitEdit);
        public const string RemitEditPersian = "ویرایش حواله ها";

        public const string RemitRemove = nameof(RemitRemove);
        public const string RemitRemovePersian = "حذف حواله ها"; 
        
        public const string RemitPrint = nameof(RemitPrint);
        public const string RemitPrintPersian = "چاپ حواله ها";

        public static readonly ReadOnlyCollection<(string claimValueEnglish, string claimValuePersian)> AllClaimValues;
        static RemitControllerClaimValues()
        {
            AllClaimValues =
                MvcClaimValuesUtilities.GetPersianAndEnglishClaimValues(typeof(RemitControllerClaimValues))
                    .ToList()
                    .AsReadOnly();
        }
    }
}
