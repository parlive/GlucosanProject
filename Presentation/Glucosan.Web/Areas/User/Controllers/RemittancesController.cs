using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Glucosan.Core.Domain.Remittance;
using Glucosan.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Glucosan.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Glucosan.Core.Domain;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Stimulsoft.Base;
using Stimulsoft.Report.Mvc;
using Stimulsoft.Report;
using Glucosan.Core.Enum.Remittance;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.Attributes;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.MvcUserAccessClaims;

namespace Glucosan.Web.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "User,Admin")]

    public class RemittancesController : Controller
    {

        private readonly IUnitOfWork UOW;

        private readonly UserManager<GLUser> _userManager;

        private readonly INotyfService _notyf;

        internal readonly IActionContextAccessor _accessor;
        private readonly string IP = "";

        public RemittancesController( IUnitOfWork unitOfWork, INotyfService notyf, UserManager<GLUser> userManager, IActionContextAccessor accessor)
        {
            UOW = unitOfWork;

            _notyf = notyf;
            _userManager = userManager;
            _accessor = accessor;
            if (_accessor.ActionContext.HttpContext.Connection.RemoteIpAddress != null)
                IP = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();

            StiLicense.LoadFromString("6vJhGtLLLz2GNviWmUTrhSqnOItdDwjBylQzQcAOiHl2AD0gPVknKsaW0un+3PuM6TTcPMUAWEURKXNso0e5OJN40hxJjK5JbrxU+NrJ3E0OUAve6MDSIxK3504G4vSTqZezogz9ehm+xS8zUyh3tFhCWSvIoPFEEuqZTyO744uk+ezyGDj7C5jJQQjndNuSYeM+UdsAZVREEuyNFHLm7gD9OuR2dWjf8ldIO6Goh3h52+uMZxbUNal/0uomgpx5NklQZwVfjTBOg0xKBLJqZTDKbdtUrnFeTZLQXPhrQA5D+hCvqsj+DE0n6uAvCB2kNOvqlDealr9mE3y978bJuoq1l4UNE3EzDk+UqlPo8KwL1XM+o1oxqZAZWsRmNv4Rr2EXqg/RNUQId47/4JO0ymIF5V4UMeQcPXs9DicCBJO2qz1Y+MIpmMDbSETtJWksDF5ns6+B0R7BsNPX+rw8nvVtKI1OTJ2GmcYBeRkIyCB7f8VefTSOkq5ZeZkI8loPcLsR4fC4TXjJu2loGgy4avJVXk32bt4FFp9ikWocI9OQ7CakMKyAF6Zx7dJF1nZw");

        }

        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitPrint)]
        public IActionResult Index(int id)
        {
            var remittances = UOW.IRemittanceRepo.GetListByMasterId(id);
            return View(remittances);
        }

        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitPrint)]
        public IActionResult PrintPage(int id,int tid)
        {
            //TempData.Keep("tmp");
            return View("PrintPage");
        }
        public IActionResult Print(int id, int tid)
        {
            var remitMaster = UOW.IRemitMasterRepo.GetById(id);
            var model = UOW.IRemittanceRepo.GetPrint(id);
            StiReport report = new StiReport();

            switch (tid)
            {
                case 1:

                    report.Load(StiNetCoreHelper.MapPath(this, "wwwroot/Reports/Report.mrt"));
                    report.Dictionary.Variables["Title"].Value = Common.EnumHelper<RemittanceType>.GetDisplayValue(remitMaster.RemittanceTypes);
                    report.Dictionary.Variables["Width"].Value = remitMaster.Quantity;
                    report.Dictionary.Variables["Date"].Value = Common.Extensions.DateTimeExtensions.ToPersianDate(remitMaster.RemitDate);
                    report.RegData("Table_1", model);
                    report.Dictionary.SynchronizeBusinessObjects();
                    return StiNetCoreViewer.GetReportResult(this, report);
                case 2:
                    report.Load(StiNetCoreHelper.MapPath(this, "wwwroot/Reports/ReportSupplies.mrt"));
                    report.Dictionary.Variables["Year"].Value = Common.Extensions.DateTimeExtensions.ToPersianYear(remitMaster.RemitDate);
                    report.Dictionary.Variables["MonthName"].Value = Common.Extensions.DateTimeExtensions.ToPersianMonth(remitMaster.RemitDate);
                    report.RegBusinessObject("SuppliesList", model);
                    report.Dictionary.SynchronizeBusinessObjects();
                    return StiNetCoreViewer.GetReportResult(this, report);
                default:
                    return View();

            }
            
        }


        public IActionResult ViewerEvent()
        {
            return StiNetCoreViewer.ViewerEventResult(this);
        }
        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitCreate)]
        public IActionResult Create()
        {
            
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public  IActionResult Create(int id, Remittance remittance)
        {
            remittance.Id = 0;
            remittance.RemitMasterId = id;
            remittance.IPAddress = null;
            remittance.AddedDate = null;
            remittance.ModifiedDate = null;

            if (ModelState.IsValid)
            {
                UOW.IRemittanceRepo.Insert(remittance);
                UOW.Save();
                return RedirectToAction(nameof(Index), new { id = id });
            }
           

            return View(remittance);
        }

        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitEdit)]
        public IActionResult Edit(int id)
        {
            
            var remittance = UOW.IRemittanceRepo.GetById(id);
            if (remittance == null)
            {
                return NotFound();
            }
            
            return View(remittance);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public  IActionResult Edit(int id,  Remittance remittance)
        {
            if (id != remittance.Id)
            {
                return NotFound();
            }

           
            remittance.IPAddress = IP;
            remittance.ModifiedDate = DateTime.Now;

            if (ModelState.IsValid)
            {
                try
                {
                    UOW.IRemittanceRepo.Update(remittance);
                    UOW.Save();
                   
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RemittanceExists(remittance.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index), new { id = remittance.RemitMasterId });
            }


            return View(remittance);
        }

        [ClaimBasedAuthorization(RemitControllerClaimValues.RemitRemove)]
        public IActionResult Delete(int id)
        {

            var remittance = UOW.IRemittanceRepo.GetById(id);

            if (remittance == null)
            {
                return NotFound();
            }

            return View(remittance);
        }

        // POST: User/Remittances/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public  IActionResult DeleteConfirmed(int id)
        {
            var remittance = UOW.IRemittanceRepo.GetById(id);
            UOW.IRemittanceRepo.Delete(remittance);
            UOW.Save();
            return RedirectToAction(nameof(Index), new { id = remittance.RemitMasterId });
        }

        private bool RemittanceExists(int id)
        {
            var remittance = UOW.IRemittanceRepo.GetById(id);

            if (remittance != null)
                return true;
            else
                return false;

        }
    }
}
