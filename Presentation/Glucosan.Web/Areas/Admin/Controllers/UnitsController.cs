using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Glucosan.Core.Domain;
using Glucosan.Data.Context;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace Glucosan.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UnitsController : Controller
    {
        private readonly GlucosanContext _context;
        private readonly IActionContextAccessor _accessor;

        public UnitsController(GlucosanContext context, IActionContextAccessor accessor)
        {
            _context = context;
            _accessor = accessor;
        }
       

        // GET: Admin/Units
        public async Task<IActionResult> Index()
        {
            var glucosanContext = _context.Units.Include(u => u.Organization);
            return View(await glucosanContext.ToListAsync());
        }


        // GET: Admin/Units/Create
        public IActionResult Create()
        {
            ViewData["OrganizationID"] = new SelectList(_context.Organizations, "Id", "OrganizationName");
            return View();
        }

        // POST: Admin/Units/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( Unit unit)
        {
            var ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
            unit.IPAddress = ip;
            unit.AddedDate = DateTime.Now;
            unit.ModifiedDate = null;
            if (ModelState.IsValid)
            {
                _context.Add(unit);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["OrganizationID"] = new SelectList(_context.Organizations, "Id", "OrganizationName", unit.OrganizationID);
            return View(unit);
        }

        // GET: Admin/Units/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var unit = await _context.Units.FindAsync(id);
            if (unit == null)
            {
                return NotFound();
            }
            ViewData["OrganizationID"] = new SelectList(_context.Organizations, "Id", "OrganizationName", unit.OrganizationID);
            return View(unit);
        }

        // POST: Admin/Units/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  Unit unit)
        {
            if (id != unit.Id)
            {
                return NotFound();
            }

            var ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
            unit.IPAddress = ip;
            unit.ModifiedDate = DateTime.Now;
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(unit);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UnitExists(unit.Id))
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
            ViewData["OrganizationID"] = new SelectList(_context.Organizations, "Id", "OrganizationName", unit.OrganizationID);
            return View(unit);
        }

        // GET: Admin/Units/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var unit = await _context.Units
                .Include(u => u.Organization)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (unit == null)
            {
                return NotFound();
            }

            return View(unit);
        }

        // POST: Admin/Units/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var unit = await _context.Units.FindAsync(id);
                _context.Units.Remove(unit);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch 
            {
                return Redirect("~/Home/Error/3");

            }
           
        }

        private bool UnitExists(int id)
        {
            return _context.Units.Any(e => e.Id == id);
        }
    }
}
