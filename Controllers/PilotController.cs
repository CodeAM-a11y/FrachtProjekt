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
    public class PilotController : Controller
    {
        private readonly FrachtDBContext _context;

        public PilotController(FrachtDBContext context)
        {
            _context = context;
        }

        // GET: Pilot
        public async Task<IActionResult> Index()
        {
            var frachtDBContext = _context.Pilot.Include(p => p.Flugzeug);
            return View(await frachtDBContext.ToListAsync());
        }

        // GET: Pilot/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pilot = await _context.Pilot
                .Include(p => p.Flugzeug)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pilot == null)
            {
                return NotFound();
            }

            return View(pilot);
        }

        // GET: Pilot/Create
        public IActionResult Create()
        {
            //var selectedList = _context.Flugzeug.Include(y=>y.Piloten)
                //.Where(x => x.Piloten.Count < 2);
            var selectedList = _context.Flugzeug.Where(x => x.Piloten.Count < 2);
            ViewData["FlugzeugId"] = new SelectList(selectedList, "Id", "Id");
            return View();
        }

        // POST: Pilot/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Vorname,Nachname,Gerburtsdatum,Berufserfahrung,FlugzeugId")] Pilot pilot)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pilot);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["FlugzeugId"] = new SelectList(_context.Flugzeug, "Id", "Id", pilot.FlugzeugId);
            return View(pilot);
        }

        // GET: Pilot/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pilot = await _context.Pilot.FindAsync(id);
            if (pilot == null)
            {
                return NotFound();
            }
            ViewData["FlugzeugId"] = new SelectList(_context.Flugzeug, "Id", "Id", pilot.FlugzeugId);
            return View(pilot);
        }

        // POST: Pilot/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Vorname,Nachname,Gerburtsdatum,Berufserfahrung,FlugzeugId")] Pilot pilot)
        {
            if (id != pilot.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pilot);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PilotExists(pilot.Id))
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
            ViewData["FlugzeugId"] = new SelectList(_context.Flugzeug, "Id", "Id", pilot.FlugzeugId);
            return View(pilot);
        }

        // GET: Pilot/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pilot = await _context.Pilot
                .Include(p => p.Flugzeug)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pilot == null)
            {
                return NotFound();
            }

            return View(pilot);
        }

        // POST: Pilot/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pilot = await _context.Pilot.FindAsync(id);
            if (pilot != null)
            {
                _context.Pilot.Remove(pilot);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PilotExists(int id)
        {
            return _context.Pilot.Any(e => e.Id == id);
        }
    }
}
