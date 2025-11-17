using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Glucosan.Core.Enum;
using Glucosan.Core.Domain;

namespace Glucosan.Core.ViewModels.TicketViewModels
{
   public class TicketDetailsViewModel:BaseEntity
    {
       
        public TicketDetailsViewModel()
        {
            if(TicketTypes==null)
                TicketTypes = new List<TicketType>();
        }
        //public int TicketId { get; set; }
        [Display(Name = "درخواست دهنده")]
        public string SenderGLUserFullName { get; set; }
        [Display(Name = "نام واحد")]
        public string SenderGLUserUnitName { get; set; }

        [Display(Name = "متن درخواست")]
        public string Body { get; set; }


        [Display(Name = "اولویت")]
        public TicketPriority TicketPriorities { get; set; }

        

        [Display(Name = "وضعیت")]
        public TicketStatus TicketStatuses { get; set; }

        //True >> viewed By one User in Unit 
        public bool FlagViewByUnit { get; set; }


        public string TicketMessageGLUserId { get; set; }
        [Display(Name = "پاسخ دهنده")]
        public string AnswerGLUserFullName { get; set; }
        public string SenderGLUserId { get; set; }
        public int ReceivedUnitId { get; set; }

        public int TicketMessageId { get; set; }


        [Display(Name = "پاسخ")]
        [Required(ErrorMessage = "مقدار {0} را وارد کنید")]
        [MaxLength(2000, ErrorMessage = "مقدار {0} نمی تواند بیش تر از {1} کاراکتر باشد")]
        public string Answer { get; set; }
       

        //True >> Answer viewed By User Sender 
        public bool FlagViewed { get; set; }

        [Display(Name = "ثبت")]
        public DateTime? AnswerAddedDate { get; set; }

        [Display(Name = "آخرین ویرایش")]
        public DateTime? AnswerModifiedDate { get; set; }

        [StringLength(100)]
        [Display(Name = "آدرس IP")]
        public string AnswerIPAddress { get; set; }

        [Display(Name = "نوع درخواست")]
        public List<TicketType> TicketTypes { get; set; }


    }
}
