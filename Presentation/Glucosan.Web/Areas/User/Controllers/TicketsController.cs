using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glucosan.Core.Domain;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Glucosan.Core.ViewModels.TicketViewModels;
using Microsoft.AspNetCore.Authorization;
using Glucosan.Common.Paging;
using AspNetCoreHero.ToastNotification.Abstractions;
using Glucosan.Core.Enum;
using Glucosan.Common.Extensions;
using Glucosan.Common;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.Attributes;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims;
using Glucosan.Web.Authorization.ClaimBasedAuthorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Glucosan.Web.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "User,Admin")]
    public class TicketsController : Controller
    {
        private readonly IUnitOfWork UOW;

        private readonly UserManager<GLUser> _userManager;

        private readonly INotyfService _notyf;
        
        internal readonly IActionContextAccessor _accessor;
        private readonly string IP = "";
        private void Notify()
        {
            //_notyf.Success("Success Notification");
            //_notyf.Success("Success Notification that closes in 10 Seconds.", 10);
            //_notyf.Error("Some Error Message");
            //_notyf.Warning("Some Error Message");
            //_notyf.Information("Information Notification - closes in 4 seconds.", 4);
            //_notyf.Custom("Custom Notification <br><b><i>closes in 5 seconds.</i></b></p>", 5, "indigo", "fa fa-gear");
            //_notyf.Custom("Custom Notification - closes in 5 seconds.", 5, "whitesmoke", "fa fa-gear");
            //_notyf.Custom("Custom Notification - closes in 10 seconds.", 10, "#B600FF", "fa fa-home");

            if (TempData["NotifyText"]!=null)
            {
                
                switch (TempData["NotifyType"].ToString())
                {
                    case "Success":
                        _notyf.Success(TempData["NotifyText"].ToString(), 5);
                        break;
                    case "Error":
                        _notyf.Error(TempData["NotifyText"].ToString(), 5);
                        break;
                    case "Information":
                        _notyf.Information(TempData["NotifyText"].ToString(), 5);
                        break;
                    case "Warning":
                        _notyf.Warning(TempData["NotifyText"].ToString(), 5);
                        break;
                }
            }
        }
        public TicketsController(IUnitOfWork unitOfWork,INotyfService notyf, UserManager<GLUser> userManager, IActionContextAccessor accessor)
        {
            UOW = unitOfWork;

            _notyf = notyf;
            _userManager = userManager;
            _accessor = accessor;
            if (_accessor.ActionContext.HttpContext.Connection.RemoteIpAddress != null)
                IP = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
        }

        [ClaimBasedAuthorization(TicketControllerClaimValues.TicketIndex)]
        public async Task<IActionResult> Index(string id,
            string sortOrder,
            string currentFilter,
            string searchString,
            int? pageNumber)
        {

            Notify();

            ViewData["CurrentSort"] = sortOrder;
            ViewData["IdSortParm"] = sortOrder == "id" ? "id_desc" : "id";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["FullNameSortParm"] = sortOrder == "FullName" ? "FullName_desc" : "FullName";
            ViewData["SUnitNameSortParm"] = sortOrder == "SUnitName" ? "SUnitName_desc" : "SUnitName";
            ViewData["RUnitNameSortParm"] = sortOrder == "RUnitName" ? "RUnitName_desc" : "RUnitName";
            ViewData["TicketPrioritiesSortParm"] = sortOrder == "TicketPriorities" ? "TicketPriorities_desc" : "TicketPriorities";
            ViewData["TicketStatusesSortParm"] = sortOrder == "TicketStatuses" ? "TicketStatuses_desc" : "TicketStatuses";


            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;


            string _userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(_userId);
            IQueryable<Ticket> ticketList = null;

            //type of page 
            switch (id)
            {
                case "all":
                    if ((User.IsInRole("Admin"))||(user.UnitID==22))
                    {
                        ticketList = UOW.ITicketRepo.GetAllList();
                        ViewData["PageTitle"] = "درخواست ها";
                    }
                    else return Redirect("~/Home/Error/1");
                    break;
                case "allArchive":
                    if (User.IsInRole("Admin"))
                    {
                        ticketList = UOW.ITicketRepo.GetAllArchive();
                        ViewData["PageTitle"] = "بایگانی";
                    }
                    else return Redirect("~/Home/Error/1");
                    break;
                case "Inbox":
                    if (User.HasClaim(ClaimStore.UserAccess, TicketControllerClaimValues.TicketInbox))
                        ticketList = UOW.ITicketRepo.GetListByUnit(user.UnitID);
                    else
                    {
                        TempData["NotifyText"] = "شما مجوز دسترسی به این صفحه را ندارید";
                        TempData["NotifyType"] = "Warning";
                        Notify();
                    }

                    
                    ViewData["PageTitle"] = "صندوق ورودی";
                    break;
                case "MyAnswers":
                    if (User.HasClaim(ClaimStore.UserAccess, TicketControllerClaimValues.TicketMyAnswers))
                        ticketList = UOW.ITicketRepo.GetAnswerListbyUserId(_userId);
                    else
                    {
                        //string d= HttpContext.Request.Path.ToString(); 
                        return Redirect("~/Account/AccessDenied?ReturnUrl=" /*+ d*/);
                    }
                    ViewData["PageTitle"] = " پاسخ های من";
                    break;
                case "OutBox":
                    if (User.HasClaim(ClaimStore.UserAccess, TicketControllerClaimValues.TicketOutBox))
                        ticketList = UOW.ITicketRepo.GetListByUserId(_userId);
                    else
                    {
                        TempData["NotifyText"] = "شما مجوز دسترسی به این صفحه را ندارید";
                        TempData["NotifyType"] = "Warning";
                        Notify();
                    }
                    ViewData["PageTitle"] = "کارتابل من";
                    break;
                case "Archive":
                    if (User.HasClaim(ClaimStore.UserAccess, TicketControllerClaimValues.TicketArchive))
                        ticketList = UOW.ITicketRepo.GetArchiveListby_Unit_User(user.UnitID, _userId);
                    else
                    {
                        TempData["NotifyText"] = "شما مجوز دسترسی به این صفحه را ندارید";
                        TempData["NotifyType"] = "Warning";
                        Notify();
                    }
                    ViewData["PageTitle"] = "بایگانی";
                    break;

                default:
                    return Redirect("~/Home/Error/2");
            }

            if (!String.IsNullOrEmpty(searchString))
            {
                if (searchString.Contains("#"))
                {
                    string str = searchString.Substring(searchString.IndexOf("#")+1, 1);
                    int _status =int.Parse(str);
                    ViewData["CurrentFilter"] = "";
                    ticketList = ticketList.Where(s => s.TicketStatuses == (TicketStatus)_status);
                }
                else
                {
                    ticketList = ticketList.Where(s => s.SenderGLUsers.FullName.Contains(searchString)
                                               || s.Id.ToString().Contains(searchString)
                                               || s.SenderGLUsers.Unit.UnitName.Contains(searchString)
                                               || s.ReceivedUnits.UnitName.Contains(searchString)
                                               || s.Body.Contains(searchString)
                                               || s.TicketMessages.Any(a => a.TextMessage.Contains(searchString))
                    );
                }
            }
            //Sort by Column
            ticketList = sortOrder switch
            {
                "id_desc" => ticketList.OrderByDescending(s => s.Id),
                "id" => ticketList.OrderBy(s => s.Id),

                "date_desc" => ticketList.OrderByDescending(s => s.AddedDate),
                "Date" => ticketList.OrderBy(s => s.AddedDate),

                "FullName_desc" => ticketList.OrderByDescending(s => s.SenderGLUsers.FullName),
                "FullName" => ticketList.OrderBy(s => s.SenderGLUsers.FullName),

                "SUnitName_desc" => ticketList.OrderByDescending(s => s.SenderGLUsers.Unit.UnitName),
                "SUnitName" => ticketList.OrderBy(s => s.SenderGLUsers.Unit.UnitName),

                "RUnitName_desc" => ticketList.OrderByDescending(s => s.ReceivedUnits.UnitName),
                "RUnitName" => ticketList.OrderBy(s => s.ReceivedUnits.UnitName),

                "TicketPriorities_desc" => ticketList.OrderByDescending(s => s.TicketPriorities),
                "TicketPriorities" => ticketList.OrderBy(s => s.TicketPriorities),


                "TicketStatuses_desc" => ticketList.OrderByDescending(s => s.TicketStatuses),
                "TicketStatuses" => ticketList.OrderBy(s => s.TicketStatuses),

                _ => ticketList
                          .OrderBy(a => a.TicketStatuses)
                          .ThenByDescending(a => a.AddedDate),
            };
            int pageSize = 10;

            return View(await PaginatedList<Ticket>.CreateAsync(ticketList.AsNoTracking(), pageNumber ?? 1, pageSize));

        }





        [ClaimBasedAuthorization(TicketControllerClaimValues.TicketIndex)]
        public async Task<IActionResult> Details(int? id)
        {

            string _userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(_userId);


            int _TicketMessageId = 0;
            string _TicketMessageGLUserId = string.Empty;
            string _answerGLUserFullName = string.Empty;
            string _answer = string.Empty;
            bool _FlagViewed = false;
            DateTime? _answerAddedDate = null;
            DateTime? _answerModifiedDate = null;

            if (id == null)
            {
                return NotFound();
            }

            var ticket = UOW.ITicketRepo.FindById((int)id);



            //Set Ticket Status to Pendding if Submited When IT User View Detail Page
            if ((user.UnitID == ticket.ReceivedUnitId) && (ticket.TicketStatuses == TicketStatus.Submited) && (!User.IsInRole("Admin")))
            {
                ticket.TicketStatuses = TicketStatus.Pendding;
                UOW.ITicketRepo.Update(ticket);
                UOW.Save();

                string msg = " تغییر وضعیت به "
              + EnumHelper<TicketStatus>.GetDisplayValue(TicketStatus.Pendding)
              + " توسط "
              + user.FullName
              + " با موفقیت ذخیره شد ";
                TicketMessage _ticketMessage = new TicketMessage()
                {
                    AddedDate = DateTime.Now,
                    TextMessage = msg,
                    TicketMessageGLUserId = user.Id,
                    IPAddress = IP,
                    FlagViewed = false,
                    TicketId = ticket.Id,
                    ModifiedDate = null,
                    TicketMessageTypes = TicketMessageType.ChangeByReceiver,
                };
                UOW.ITicketMessageRepo.Insert(_ticketMessage);
                UOW.Save();

                TempData["NotifyText"] = msg;
                TempData["NotifyType"] = "Information";

            }


            var TicketMessage = UOW.ITicketMessageRepo.GetByTicketId((int)id);
              
            if (TicketMessage != null)
            {
                _TicketMessageId = TicketMessage.Id;
                _TicketMessageGLUserId = TicketMessage.TicketMessageGLUserId;
                _answerGLUserFullName = TicketMessage.TicketMessageGLUsers.FullName;
                _answer = TicketMessage.TextMessage;
                _FlagViewed = TicketMessage.FlagViewed;
                _answerAddedDate = TicketMessage.AddedDate;
                _answerModifiedDate = TicketMessage.ModifiedDate;
            }

            TicketDetailsViewModel model = new TicketDetailsViewModel
            {
                Id = ticket.Id,
                AddedDate = ticket.AddedDate,
                IPAddress = ticket.IPAddress,
                Body = ticket.Body,
                TicketPriorities = ticket.TicketPriorities,
                //TicketTypes = ticket.TicketTypes,
                TicketStatuses = ticket.TicketStatuses,
                FlagViewByUnit = ticket.FlagViewByUnit,
                SenderGLUserFullName = ticket.SenderGLUsers.FullName,
                SenderGLUserUnitName =" از "+ ticket.SenderGLUsers.Unit.UnitName+" به "+ ticket.ReceivedUnits.UnitName,
                ModifiedDate = ticket.ModifiedDate,
                TicketMessageGLUserId = _TicketMessageGLUserId,
                AnswerGLUserFullName = _answerGLUserFullName,
                FlagViewed = _FlagViewed,
                TicketMessageId = _TicketMessageId,
                Answer = _answer,
                AnswerAddedDate = _answerAddedDate,
                AnswerModifiedDate = _answerModifiedDate,
                SenderGLUserId=ticket.SenderGLUserId,
                ReceivedUnitId=ticket.ReceivedUnitId
            };

            //Load Selected User ticketTypes 
            ////////show all checkbox of IT Unit//////////
            var TicketTypes = UOW.ITicketTypeRepo.GetListByUnitId(ticket.ReceivedUnitId);
            /////////////checked
            var TicketTypeMembers = UOW.ITicketTypeMemberRepo.GetListByTicketId((int)id);

            foreach (var item in TicketTypes)
            {
                foreach (var item2 in TicketTypeMembers)
                {
                    if (item.Id == item2.TicketTypeId) item.Selected = true;
                }
                TicketType NewticketType = new TicketType()
                {
                    Id = item.Id,
                    Selected = item.Selected,
                    TypeTitle = item.TypeTitle
                };
                model.TicketTypes.Add(NewticketType);
            }

            if (ticket == null)
            {
                return NotFound();
            }
            ViewData["PageTitle"] = "جزئیات درخواست";

            Notify();
            return View(model);
        }


      

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(int ticketId, string ticketMessages)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var ticket = UOW.ITicketRepo.FindById(ticketId);
                    string userId = _userManager.GetUserId(User);
                    var user = await _userManager.FindByIdAsync(userId);
                    TicketMessageType ticketMessageType = TicketMessageType.Sender;
                    if (user.UnitID != ticket.ReceivedUnitId) ticketMessageType = TicketMessageType.Receiver;

                    TicketMessage ticketMessage = new TicketMessage()
                    {
                        AddedDate=DateTime.Now ,
                        TextMessage = ticketMessages,
                        TicketMessageGLUserId = user.Id,
                        IPAddress = IP,
                        FlagViewed = false,
                        TicketId = ticketId,
                        ModifiedDate=null,
                        TicketMessageTypes= ticketMessageType,
                    };
                     UOW.ITicketMessageRepo.Insert(ticketMessage);
                    if (UOW.Save())
                    {
                        TempData["NotifyText"] = "پیام شما با موفقیت ارسال شد";
                        TempData["NotifyType"] = "Success";
                        return Redirect("~/User/Tickets/Details/" + ticketId.ToString());
                    }else
                    {
                        TempData["NotifyText"] = "خطا در ارسال اطلاعات رخ داده است";
                        TempData["NotifyType"] = "Error";
                        return Redirect("~/User/Tickets/Details/" + ticketId.ToString());
                    }


                }
                catch 
                {
                    TempData["NotifyText"] = "خطا در ارسال اطلاعات رخ داده است";
                    TempData["NotifyType"] = "Error";
                    return Redirect("~/User/Tickets/Details/" + ticketId.ToString());

                }
            }
            return View();

        }

        [HttpGet]
        public JsonResult GetListByUnitId(int Id)
        {
            var UnitList = new SelectList(UOW.ITicketTypeRepo.GetListByUnitId(Id), "Id", "TypeTitle");
            return Json(UnitList);

        }
        [ClaimBasedAuthorization(TicketControllerClaimValues.TicketCreate)]
        public async Task<IActionResult> CreateAsync()
        {
            var user = await _userManager.FindByIdAsync(_userManager.GetUserId(User));
            //ViewData["ReceivedUnitId"] = new SelectList(context.Units.Where(a => a.Id != user.UnitID), "Id", "UnitName");
            ViewData["PageTitle"] = " ارسال درخواست";
            TicketCreateEditViewModel ticketCreateViewModel = new TicketCreateEditViewModel()
            {
                TicketTypes = UOW.ITicketTypeRepo.GetListByUnitId(UOW.IUnitRepo.GetAllEnableReceiveTicket(user.UnitID).FirstOrDefault().Id),
            };

            ViewData["ReceivedUnitId"] = new SelectList(UOW.IUnitRepo.GetAllEnableReceiveTicket(user.UnitID), "Id", "UnitName");
            return View(ticketCreateViewModel);
        }


        [ClaimBasedAuthorization(TicketControllerClaimValues.TicketCreate)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(TicketCreateEditViewModel ticket)
        {

            var uid = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(uid);

            ticket.IPAddress = IP;
            ticket.AddedDate = DateTime.Now;
            ticket.ModifiedDate = null;
            ticket.TicketStatuses = TicketStatus.Submited;
            ticket.SenderGLUserId = uid.ToString();
            ticket.FlagViewByUnit = false;

            //Send Only For IT Unit/////
            ticket.ReceivedUnitId = ticket.ReceivedUnitId;//
            ////////////////////////////
            int NumberOfTypes = 0;
            for (int i = 0; i < ticket.TicketTypes.Count; i++)
            {
                ModelState.Remove("TicketTypes[" + i + "].TypeTitle");
                if (ticket.TicketTypes[i].Selected) NumberOfTypes += 1;
            }


            if (ModelState.IsValid)
            {
                if (NumberOfTypes > 0)
                {
                    Ticket NewTicket = new Ticket()
                    {
                        AddedDate = ticket.AddedDate,
                        ModifiedDate = ticket.ModifiedDate,
                        Body = ticket.Body,
                        FlagViewByUnit = ticket.FlagViewByUnit,
                        IPAddress = ticket.IPAddress,
                        ReceivedUnitId = ticket.ReceivedUnitId,
                        SenderGLUserId = ticket.SenderGLUserId,
                        TicketPriorities = ticket.TicketPriorities,
                        TicketStatuses = ticket.TicketStatuses,
                    };
                    UOW.ITicketRepo.Insert(NewTicket);
                    UOW.Save();

                    int _identityId = NewTicket.Id;

                    List<TicketTypeMember> TicketTypeMemberList = new List<TicketTypeMember>();

                    foreach (var item in ticket.TicketTypes)
                    {
                        if (item.Selected)
                        {
                            TicketTypeMember ticketTypeMember = new TicketTypeMember()
                            {
                                TicketId = NewTicket.Id,
                                TicketTypeId = item.Id
                            };
                            TicketTypeMemberList.Add(ticketTypeMember);
                        }
                    }
                    if (TicketTypeMemberList.Count > 0)
                    {
                        UOW.ITicketTypeMemberRepo.AddRange(TicketTypeMemberList);
                        UOW.Save();
                        TempData["NotifyText"] = "درخواست شما با موفقیت ارسال گردید";
                        TempData["NotifyType"] = "Success";
                        return RedirectToAction(nameof(Index), new { id = "OutBox" });

                    }

                }



            }

            TempData["NotifyText"] = "لطفا یک نوع برای درخواست خود انتخاب نمائید";
            TempData["NotifyType"] = "Error";
            Notify();
            ticket.TicketTypes = UOW.ITicketTypeRepo.GetListByUnitId(ticket.ReceivedUnitId);
            ViewData["ReceivedUnitId"] = new SelectList(UOW.IUnitRepo.GetAllEnableReceiveTicket(user.UnitID), "Id", "UnitName");

            return View(ticket);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TicketCreateEditViewModel ticket)
        {
            string _userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(_userId);
            var _ticket = UOW.ITicketRepo.FindById(ticket.Id);
            if ((_ticket.SenderGLUserId == _userId) && (_ticket.TicketStatuses == TicketStatus.Submited))
            {
                int NumberOfTypes = 0;
                for (int i = 0; i < ticket.TicketTypes.Count; i++)
                {
                    ModelState.Remove("TicketTypes[" + i + "].TypeTitle");
                    if (ticket.TicketTypes[i].Selected) NumberOfTypes += 1;
                }
                if (NumberOfTypes > 0)
                {
                    if (ModelState.IsValid)
                    {
                        try
                        {
                            _ticket.Body = ticket.Body;
                            _ticket.ModifiedDate = DateTime.Now;
                            _ticket.TicketPriorities = ticket.TicketPriorities;

                            

                            List<TicketTypeMember> _TicketTypeMemberList = new List<TicketTypeMember>();
                            foreach (var item in ticket.TicketTypes)
                            {
                                if (item.Selected)
                                {
                                    TicketTypeMember _ticketTypeMember = new TicketTypeMember()
                                    {
                                        TicketId = ticket.Id,
                                        TicketTypeId = item.Id
                                    };
                                    _TicketTypeMemberList.Add(_ticketTypeMember);
                                }
                            }
                            if (_TicketTypeMemberList.Count > 0)
                            {
                                UOW.ITicketRepo.Update(_ticket);
                                UOW.Save();

                                UOW.ITicketTypeMemberRepo.RemoveRangeByTicketId(ticket.Id);
                                UOW.Save();

                                UOW.ITicketTypeMemberRepo.AddRange(_TicketTypeMemberList);
                                UOW.Save();


                                //Add log for edition
                                string msg = " ویرایش درخواست توسط " + user.FullName + " با موفقیت ذخیره شد ";
                                TicketMessage TicketMessage = new TicketMessage()
                                {
                                    AddedDate = DateTime.Now,
                                    TextMessage = msg,
                                    TicketMessageGLUserId = _userId,
                                    IPAddress = IP,
                                    FlagViewed = false,
                                    TicketId = ticket.Id,
                                    ModifiedDate = null,
                                    TicketMessageTypes = Core.Enum.TicketMessageType.ChangeBySender,
                                };
                                 UOW.ITicketMessageRepo.Insert(TicketMessage);
                                UOW.Save();

                                    TempData["NotifyText"] = msg;
                                TempData["NotifyType"] = "Success";
                            }
                        }
                        catch 
                        {
                            TempData["NotifyText"] = "خطا در ارسال اطلاعات رخ داده است";
                            TempData["NotifyType"] = "Error";
                            return RedirectToAction(nameof(Index), new { id = "OutBox" });


                        }
                    }

                }
                else
                {
                    TempData["NotifyText"] = "لطفا یک نوع برای درخواست خود انتخاب نمائید";
                    TempData["NotifyType"] = "Error";
                }

            }
            else
            {
                TempData["NotifyText"] = "در وضعیت جاری امکان تغییر در خواست وجود ندارد";
                TempData["NotifyType"] = "Warning";
            }
            return RedirectToAction(nameof(Index), new { id = "OutBox" });

        }



        // POST: User/Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public  IActionResult DeleteConfirmed(int id)
        {
              UOW.ITicketRepo.DeleteById(id);
             UOW.Save();
            return Redirect("~/User/Tickets/Index/all");
        }

       
        [HttpPost]
        public async Task<IActionResult> SetStatus(int ticketId, int ticketStatus,string TicketMsg)
        {
            var ticket = UOW.ITicketRepo.FindById(ticketId);
            string _userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(_userId);
            if (string.IsNullOrWhiteSpace(TicketMsg))
            {
                TempData["NotifyText"] = "خطا در ارسال اطلاعات رخ داده است";
                TempData["NotifyType"] = "Error";
            }
            else
            {
               

                bool IS_Editable = false;

                if ((User.IsInRole("Admin")) || (user.UnitID == ticket.ReceivedUnitId))

                    IS_Editable = true;
                else
                {
                    if ((ticket.TicketStatuses == TicketStatus.Closed) || (ticket.TicketStatuses == TicketStatus.Done))
                    {
                        IS_Editable = true;
                    }
                    else
                    {
                        if ((ticket.TicketStatuses == TicketStatus.Submited) && (_userId == ticket.SenderGLUserId) && (TimeSpanExtensions.CheckDuration(ticket.AddedDate, 1)))
                            IS_Editable = true;
                        else
                        {
                            DateTime? dt = UOW.ITicketMessageRepo.GetLastStatusByTicketId(ticketId, TicketStatus.Cancel, _userId).AddedDate;
                            if ((ticket.TicketStatuses == TicketStatus.Cancel) && (_userId == ticket.SenderGLUserId) && (TimeSpanExtensions.CheckDuration(dt, 1)))
                                IS_Editable = true;
                            else
                                IS_Editable = false;
                        }
                    }

                }



                if ((IS_Editable))
                {
                    TicketStatus _ticketStatusResult = (TicketStatus)ticketStatus;
                    if (ticket.TicketStatuses == _ticketStatusResult)
                    {
                        switch (ticket.TicketStatuses)
                        {
                            case TicketStatus.Submited:
                                _ticketStatusResult = TicketStatus.Pendding;
                                break;
                            case TicketStatus.Pendding:
                                _ticketStatusResult = TicketStatus.Submited;
                                break;
                            case TicketStatus.Suspended:
                                _ticketStatusResult = TicketStatus.Submited;
                                break;
                            case TicketStatus.Cancel:
                                _ticketStatusResult = TicketStatus.Submited;
                                break;
                            case TicketStatus.Done:
                                _ticketStatusResult = TicketStatus.Submited;
                                break;
                            case TicketStatus.Closed:
                                _ticketStatusResult = TicketStatus.Submited;
                                break;

                        }
                    }


                    ticket.TicketStatuses = _ticketStatusResult;
                    ticket.ModifiedDate = DateTime.Now;
                    UOW.ITicketRepo.Update(ticket);
                    UOW.Save();




                    TicketMessageType _ticketMessageType = TicketMessageType.ChangeByReceiver;
                    if (user.UnitID != ticket.ReceivedUnitId) _ticketMessageType = TicketMessageType.ChangeBySender;

                    string msg = " تغییر وضعیت به "
                        + EnumHelper<TicketStatus>.GetDisplayValue(_ticketStatusResult)
                        + " توسط "
                        + user.FullName
                        + " با موفقیت ذخیره شد ";
                    TicketMessage TicketMessage = new TicketMessage()
                    {
                        AddedDate = DateTime.Now,
                        TextMessage = msg,
                        TicketMessageGLUserId = user.Id,
                        IPAddress = IP,
                        FlagViewed = false,
                        TicketId = ticketId,
                        ModifiedDate = null,
                        TicketMessageTypes = _ticketMessageType,
                        TicketStatuses = ticket.TicketStatuses
                    };

                    UOW.ITicketMessageRepo.Insert(TicketMessage);
                    ; if (UOW.Save())
                    {
                        TicketMessage TicketMessage2 = new TicketMessage()
                        {
                            AddedDate = DateTime.Now,
                            TextMessage = TicketMsg,
                            TicketMessageGLUserId = user.Id,
                            IPAddress = IP,
                            FlagViewed = false,
                            TicketId = ticketId,
                            ModifiedDate = null,
                            TicketMessageTypes = _ticketMessageType,
                            TicketStatuses = ticket.TicketStatuses
                        };

                        UOW.ITicketMessageRepo.Insert(TicketMessage2);
                        if (UOW.Save())
                        {
                            TempData["NotifyText"] = TicketMessage.TextMessage;
                            TempData["NotifyType"] = "Information";
                        }
                        else
                        {
                            TempData["NotifyText"] = "خطا در ارسال اطلاعات رخ داده است";
                            TempData["NotifyType"] = "Error";
                        }


                    }
                    else
                    {
                        TempData["NotifyText"] = "خطا در ارسال اطلاعات رخ داده است";
                        TempData["NotifyType"] = "Error";
                    }

                }
                else
                {
                    TempData["NotifyText"] = "در وضعیت جاری امکان تغییر اطلاعات وجود ندارد";
                    TempData["NotifyType"] = "Error";
                }

            }
            return await IndexToRedirect(ticket.Id);


            //}
        }
        public async Task<IActionResult> IndexToRedirect(int tid)
        {
            var _ticket = UOW.ITicketRepo.FindById(tid);
            string IndexType = "";
            string _userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(_userId);
            if (_ticket.TicketStatuses == TicketStatus.Closed)
                IndexType = "Archive";
            else
            {
                if (User.IsInRole("Admin"))
                {
                    IndexType = "all";
                }
                else
                {
                    if (user.UnitID == _ticket.ReceivedUnitId)
                        IndexType = "Inbox";
                    else
                        IndexType = "OutBox";
                }
            }
            return RedirectToAction(nameof(Index), new { id = IndexType });


        }
    }
}
