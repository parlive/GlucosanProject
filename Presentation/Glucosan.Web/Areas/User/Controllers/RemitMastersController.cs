using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Glucosan.Core.Domain.Remittance;
using Microsoft.AspNetCore.Authorization;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Glucosan.Core.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Text;
using ExcelDataReader;
using System.Globalization;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.Attributes;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims;

namespace Glucosan.Web.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "User,Admin")]

    public class RemitMastersController : Controller
    {
        private readonly IWebHostEnvironment _appEnvironment;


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

            if (TempData["NotifyText"] != null)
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

        public RemitMastersController(IWebHostEnvironment appEnvironment, IUnitOfWork unitOfWork, INotyfService notyf, UserManager<GLUser> userManager, IActionContextAccessor accessor)
        {
           

            _appEnvironment = appEnvironment;

            UOW = unitOfWork;

            _notyf = notyf;
            _userManager = userManager;
            _accessor = accessor;
            if (_accessor.ActionContext.HttpContext.Connection.RemoteIpAddress != null)
                IP = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
        }

        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitIndex)]
        public IActionResult Index()
        {
            Notify();
            var s = UOW.IRemitMasterRepo.GetAllListIncludeUser();
            return View(s );
        }

        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitCreate)]

        public IActionResult Create()
        {
           
            RemitMaster remitMaster = new RemitMaster 
            {
                RemitDate=DateTime.Now,
                FARemitDate=Common.Extensions.DateTimeExtensions.ToStringEnDate(DateTime.Now) 
            };
            return View(remitMaster);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( RemitMaster remitMaster /*, IFormFile postedFile*/)
        {

            CultureInfo.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
            remitMaster.RemitDate = DateTime.Parse(remitMaster.FARemitDate, CultureInfo.CurrentCulture);
            //remitMaster.RemitDate = DateTime.SpecifyKind((DateTime)remitMaster.RemitDate, DateTimeKind.Utc);

            bool IsVaildFile = false;
            var uid = _userManager.GetUserId(User);
            remitMaster.GLUserId = uid;
            remitMaster.IPAddress = IP;
            remitMaster.AddedDate = DateTime.Now;
            remitMaster.ModifiedDate = null;
            if (remitMaster.RemitDate == null)
                remitMaster.RemitDate = DateTime.Now;

            ModelState.Remove("RemitDate");
            if (ModelState.IsValid)
            {

                var files = HttpContext.Request.Form.Files;
                 List<Remittance> remitList = new List<Remittance>();
                if (files.Count == 1)
                {
                    foreach (var item in files)
                    {
                        string Fileextension = Path.GetExtension(item.FileName);
                        if (item.Length > 0 && item != null)
                        {
                            if (Fileextension == ".xls" || Fileextension == ".xlsx")
                            {
                                IsVaildFile = true;
                            }
                        }
                    }
                }
                
                if (IsVaildFile)
                {

                    UOW.IRemitMasterRepo.Insert(remitMaster);
                    UOW.Save();
                    foreach (var item in files)
                    {
                        string Fileextension = Path.GetExtension(item.FileName);
                        if (item.Length > 0 && item != null)
                        {
                            if (Fileextension == ".xls" || Fileextension == ".xlsx")
                            {
                                string file_name = "MeetRemittanceMaster.xlsx";//Guid.NewGuid().ToString().Replace("-", "") + "_" + item.FileName;
                                string uploads = Path.Combine(_appEnvironment.WebRootPath, "Files");
                                string urlPart = uploads + "/" + file_name;
                                string extension = Path.GetExtension(urlPart);

                                using (var fileStream = new FileStream(Path.Combine(uploads, file_name), FileMode.Create))
                                {
                                    await item.CopyToAsync(fileStream);
                                }
                                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                                using (var stream = System.IO.File.Open(urlPart, FileMode.Open, FileAccess.Read))
                                {
                                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                                    {
                                        do
                                        {
                                            while (reader.Read())
                                            {
                                                int t = 0;
                                                if (int.TryParse(reader.GetValue(0).ToString(), out t))
                                                {

                                                    remitList.Add(new Remittance
                                                    {
                                                        RemitMasterId = remitMaster.Id,
                                                        IPAddress = null,
                                                        ModifiedDate = null,
                                                        AddedDate = DateTime.Now,
                                                        Number = int.Parse(reader.GetValue(0).ToString()),
                                                        FirstName = reader.GetValue(1).ToString(),
                                                        LastName = reader.GetValue(2).ToString(),
                                                        PersonalCode = reader.GetValue(3).ToString(),
                                                        NationalCode = reader.GetValue(5).ToString(),
                                                        ContractType = reader.GetValue(6).ToString(),
                                                        OrganizationUnit = reader.GetValue(7).ToString(),

                                                    });
                                                }
                                            }
                                        } while (reader.NextResult());
                                    }

                                }

                            }

                        }
                    }
                    UOW.IRemittanceRepo.InsertRange(remitList);
                    UOW.Save();
                    TempData["NotifyText"] = "اطلاعات حواله با موفقیت ذخیره گردید";
                    TempData["NotifyType"] = "Success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["NotifyText"] = " اطلاعات فایل ارسالی صحیح نیست";
                    TempData["NotifyType"] = "Error";
                }
            }
            else
            {
                TempData["NotifyText"] = "اطلاعات معتبر نیست";
                TempData["NotifyType"] = "Error";
                

            }
            Notify();
            return View(remitMaster);
        }

        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitEdit)]
        public IActionResult Edit(int id)
        {
           
            var remitMaster = UOW.IRemitMasterRepo.GetById(id);
            remitMaster.FARemitDate = Common.Extensions.DateTimeExtensions.ToStringEnDate((DateTime)remitMaster.RemitDate);
            if (remitMaster == null)
            {
                return NotFound();
            }
            return View(remitMaster);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id,  RemitMaster remitMaster)
        {
            if (id != remitMaster.Id)
            {
                return NotFound();
            }

            CultureInfo.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
            remitMaster.RemitDate = DateTime.Parse(remitMaster.FARemitDate, CultureInfo.CurrentCulture);
            var uid = _userManager.GetUserId(User);
            remitMaster.GLUserId = uid;
            remitMaster.IPAddress = IP;
            remitMaster.ModifiedDate = DateTime.Now;
            if (remitMaster.RemitDate == null)
                remitMaster.RemitDate = DateTime.Now;
            ModelState.Remove("RemitDate");
            if (ModelState.IsValid)
            {
                try
                {
                    UOW.IRemitMasterRepo.Update(remitMaster);
                    UOW.Save();
                    TempData["NotifyText"] = "اطلاعات حواله با موفقیت ذخیره گردید";
                    TempData["NotifyType"] = "Success";
                }
                catch
                {
                    TempData["NotifyText"] = "اطلاعات معتبر نیست";
                    TempData["NotifyType"] = "Error";

                }
               
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["NotifyText"] = "اطلاعات معتبر نیست";
                TempData["NotifyType"] = "Error";
            }
            Notify();
            return View(remitMaster);
        }

        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitRemove)]

        public IActionResult Delete(int id)
        {
            var remitMaster = UOW.IRemitMasterRepo.GetById(id);
            if (remitMaster == null)
            {
                return NotFound();
            }

            return View(remitMaster);
        }

        // POST: User/RemitMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {

            UOW.IRemitMasterRepo.DeleteById(id);
            UOW.Save();
            return RedirectToAction(nameof(Index));
        }

        private bool RemitMasterExists(int id)
        {
            var remitMaster = UOW.IRemitMasterRepo.GetById(id);

            if (remitMaster != null)
                return true;
            else
                return false;
        }
    }
}
