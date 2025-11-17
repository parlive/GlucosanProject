using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Glucosan.Core.Domain.Bascool;
using Glucosan.Data.Context;
using Microsoft.AspNetCore.Authorization;

namespace Glucosan.Web.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "User,Admin")]
    public class BascoolsController : Controller
    {
        private readonly GlucosanContext _context;

        public BascoolsController(GlucosanContext context)
        {
            _context = context;
        }

        // GET: User/Bascools
        public async Task<IActionResult> Index()
        {
            var glucosanContext = _context.Bascools.Include(b => b.GLUsers);
            return View(await glucosanContext.ToListAsync());
        }

        // GET: User/Bascools/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bascool = await _context.Bascools
                .Include(b => b.GLUsers)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bascool == null)
            {
                return NotFound();
            }

            return View(bascool);
        }

        // GET: User/Bascools/Create
        public IActionResult Create()
        {
            ViewData["GLUserId"] = new SelectList(_context.Users, "Id", "Id");
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( Bascool bascool)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bascool);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GLUserId"] = new SelectList(_context.Users, "Id", "Id", bascool.GLUserId);
            return View(bascool);
        }

        // GET: User/Bascools/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bascool = await _context.Bascools.FindAsync(id);
            if (bascool == null)
            {
                return NotFound();
            }
            ViewData["GLUserId"] = new SelectList(_context.Users, "Id", "Id", bascool.GLUserId);
            return View(bascool);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  Bascool bascool)
        {
            if (id != bascool.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bascool);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BascoolExists(bascool.Id))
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
            ViewData["GLUserId"] = new SelectList(_context.Users, "Id", "Id", bascool.GLUserId);
            return View(bascool);
        }

        // GET: User/Bascools/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bascool = await _context.Bascools
                .Include(b => b.GLUsers)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bascool == null)
            {
                return NotFound();
            }

            return View(bascool);
        }

        // POST: User/Bascools/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bascool = await _context.Bascools.FindAsync(id);
            _context.Bascools.Remove(bascool);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BascoolExists(int id)
        {
            return _context.Bascools.Any(e => e.Id == id);
        }
    }
}
