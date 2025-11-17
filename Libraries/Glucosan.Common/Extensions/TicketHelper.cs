using Glucosan.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Common.Extensions
{
    public static class TicketHelper
    {
        public static string TicketStatusTheme(TicketStatus status)
        {
            string result = "";
            switch (status)
            {
                case Core.Enum.TicketStatus.Submited:
                    result = "twitter";
                    break;
                case Core.Enum.TicketStatus.Pendding:
                    result = "primary";
                    break;
                case Core.Enum.TicketStatus.Suspended:
                    result = "warning";
                    break;
                case Core.Enum.TicketStatus.Done:
                    result = "success";
                    break;
                case Core.Enum.TicketStatus.Cancel:
                    result = "danger";
                    break; 
                case Core.Enum.TicketStatus.Closed:
                    result = "dark";
                    break; 
               
            }
            return result;
        }

        public static string TicketStatusIcon(TicketStatus status)
        {
            string result = "";
            switch (status)
            {
                case Core.Enum.TicketStatus.Submited:
                    result = "icon-save";
                    break;
                case Core.Enum.TicketStatus.Pendding:
                    result = "icon-play-circle";
                    break;
                case Core.Enum.TicketStatus.Suspended:
                    result = "icon-pause-circle";
                    break;
                case Core.Enum.TicketStatus.Done:
                    result = "icon-check-circle";
                    break;
                case Core.Enum.TicketStatus.Cancel:
                    result = "icon-delete";
                    break;
                case Core.Enum.TicketStatus.Closed:
                    result = "icon-file-text";
                    break;
               
            }
            return result;
        }
    }
    
}
