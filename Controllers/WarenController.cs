using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FrachtProjekt.Models;

namespace FrachtProjekt.Controllers
{
    public class WarenController : Controller
    {
        private readonly FrachtDBContext _context;

        public WarenController(FrachtDBContext context)
        {
            _context = context;
        }

        // GET: Waren
        public async Task<IActionResult> Index()
        {
            var frachtDBContext = _context.Waren.Include(w => w.Kunde);
            return View(await frachtDBContext.ToListAsync());
        }

        // GET: Waren/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var waren = await _context.Waren
                .Include(w => w.Kunde)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (waren == null)
            {
                return NotFound();
            }

            return View(waren);
        }

        // GET: Waren/Create
        public IActionResult Create()
        {
            ViewData["KundeId"] = new SelectList(_context.Kunde, "Id", "Id");
            return View();
        }

        // POST: Waren/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Ware,Gewicht,KundeId")] Waren waren)
        {
            if (ModelState.IsValid)
            {
                _context.Add(waren);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["KundeId"] = new SelectList(_context.Kunde, "Id", "Id", waren.KundeId);
            return View(waren);
        }

        // GET: Waren/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var waren = await _context.Waren.FindAsync(id);
            if (waren == null)
            {
                return NotFound();
            }
            ViewData["KundeId"] = new SelectList(_context.Kunde, "Id", "Id", waren.KundeId);
            return View(waren);
        }

        // POST: Waren/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Ware,Gewicht,KundeId")] Waren waren)
        {
            if (id != waren.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(waren);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarenExists(waren.Id))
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
            ViewData["KundeId"] = new SelectList(_context.Kunde, "Id", "Id", waren.KundeId);
            return View(waren);
        }

        // GET: Waren/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var waren = await _context.Waren
                .Include(w => w.Kunde)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (waren == null)
            {
                return NotFound();
            }

            return View(waren);
        }

        // POST: Waren/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var waren = await _context.Waren.FindAsync(id);
            if (waren != null)
            {
                _context.Waren.Remove(waren);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WarenExists(int id)
        {
            return _context.Waren.Any(e => e.Id == id);
        }
    }
}
