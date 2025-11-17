using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Glucosan.Core.Domain;
using Glucosan.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Glucosan.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class TicketTypesController : Controller
    {
        private readonly GlucosanContext _context;
        private readonly IActionContextAccessor _accessor;


        public TicketTypesController(GlucosanContext context, IActionContextAccessor accessor)
        {
            _context = context;
            _accessor = accessor;


        }
        // GET: Admin/TicketTypes
        public async Task<IActionResult> Index(int? id)
        {
            ViewData["PageTitle"] = "نوع درخواست";
            if (id != null)
                return View(await _context.TicketTypes.Where(a => a.UnitId == id).Include(a => a.Units).ToListAsync());
            else
                return View(await _context.TicketTypes.Include(a => a.Units).ToListAsync());

        }


        // GET: Admin/TicketTypes/Create
        public IActionResult Create()
        {
            ViewData["PageTitle"] = "ثبت نوع درخواست";
            ViewData["UnitId"] = new SelectList(_context.Units, "Id", "UnitName");
            return View();
        }

        // POST: Admin/TicketTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( TicketType ticketType)
        {

            var ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
            ticketType.IPAddress = ip;
            ticketType.AddedDate = DateTime.Now;
            ticketType.ModifiedDate = null;
            if (ModelState.IsValid)
            {
                _context.Add(ticketType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PageTitle"] = "ثبت نوع درخواست";
            ViewData["UnitId"] = new SelectList(_context.Units, "Id", "UnitName");
            return View(ticketType);
        }

        // GET: Admin/TicketTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticketType = await _context.TicketTypes.FindAsync(id);
            if (ticketType == null)
            {
                return NotFound();
            }
            ViewData["PageTitle"] = "ویرایش نوع درخواست";

            ViewData["UnitId"] = new SelectList(_context.Units, "Id", "UnitName");

            return View(ticketType);
        }

        // POST: Admin/TicketTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  TicketType ticketType)
        {
            if (id != ticketType.Id)
            {
                return NotFound();
            }

            var ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
            ticketType.IPAddress = ip;
            ticketType.ModifiedDate = DateTime.Now;
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ticketType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TicketTypeExists(ticketType.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["PageTitle"] = "ویرایش نوع درخواست";

            ViewData["UnitId"] = new SelectList(_context.Units, "Id", "UnitName");

            return View(ticketType);
        }

        // GET: Admin/TicketTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticketType = await _context.TicketTypes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ticketType == null)
            {
                return NotFound();
            }
            ViewData["PageTitle"] = "حذف نوع درخواست";

            return View(ticketType);
        }

        // POST: Admin/TicketTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticketType = await _context.TicketTypes.FindAsync(id);
            _context.TicketTypes.Remove(ticketType);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TicketTypeExists(int id)
        {
            return _context.TicketTypes.Any(e => e.Id == id);
        }
    }
}
