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
    public class FlugzeugController : Controller
    {
        private readonly FrachtDBContext _context;

        public FlugzeugController(FrachtDBContext context)
        {
            _context = context;
        }

        // GET: Flugzeug
        public async Task<IActionResult> Index()
        {
            var frachtDBContext = _context.Flugzeug.Include(x => x.Frachtflug);
            return View(await frachtDBContext.ToListAsync());
        }

        // GET: Flugzeug/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flugzeug = await _context.Flugzeug
                .FirstOrDefaultAsync(m => m.Id == id);
            if (flugzeug == null)
            {
                return NotFound();
            }

            return View(flugzeug);
        }

        // GET: Flugzeug/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Flugzeug/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Modell,Tragkraft,Frachtraum_Volumen,Treibstoff_Kapazität,Treibstoff_Verbrauch")] Flugzeug flugzeug)
        {
            if (ModelState.IsValid)
            {
                _context.Add(flugzeug);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(flugzeug);
        }

        // GET: Flugzeug/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flugzeug = await _context.Flugzeug.FindAsync(id);
            if (flugzeug == null)
            {
                return NotFound();
            }
            return View(flugzeug);
        }

        // POST: Flugzeug/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Modell,Tragkraft,Frachtraum_Volumen,Treibstoff_Kapazität,Treibstoff_Verbrauch")] Flugzeug flugzeug)
        {
            if (id != flugzeug.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(flugzeug);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FlugzeugExists(flugzeug.Id))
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
            return View(flugzeug);
        }

        // GET: Flugzeug/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flugzeug = await _context.Flugzeug
                .FirstOrDefaultAsync(m => m.Id == id);
            if (flugzeug == null)
            {
                return NotFound();
            }

            return View(flugzeug);
        }

        // POST: Flugzeug/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var flugzeug = await _context.Flugzeug.FindAsync(id);
            if (flugzeug != null)
            {
                _context.Flugzeug.Remove(flugzeug);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FlugzeugExists(int id)
        {
            return _context.Flugzeug.Any(e => e.Id == id);
        }
    }
}
