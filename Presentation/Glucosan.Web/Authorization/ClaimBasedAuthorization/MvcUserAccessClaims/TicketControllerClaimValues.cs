using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims
{
    public static class TicketControllerClaimValues
    {
        public const string TicketIndex = nameof(TicketIndex);
        public const string TicketIndexPersian = "درخواست ها";

        public const string TicketCreate= nameof(TicketCreate);
        public const string TicketCreatePersian = "ثبت درخواست";

        public const string TicketInbox = nameof(TicketInbox);
        public const string TicketInboxPersian = "صندوق ورودی";
        
        public const string TicketOutBox = nameof(TicketOutBox);
        public const string TicketOutBoxPersian = "کارتابل من";

        public const string TicketMyAnswers = nameof(TicketMyAnswers);
        public const string TicketMyAnswersPersian = "پاسخ های من";

       public const string TicketArchive = nameof(TicketArchive);
       public const string TicketArchivePersian = "بایگانی";

       

        public static readonly ReadOnlyCollection<(string claimValueEnglish, string claimValuePersian)> AllClaimValues;
        static TicketControllerClaimValues()
        {
            AllClaimValues =
                MvcClaimValuesUtilities.GetPersianAndEnglishClaimValues(typeof(TicketControllerClaimValues))
                    .ToList()
                    .AsReadOnly();
        }
    }
}
