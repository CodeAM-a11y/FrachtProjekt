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
    public class FrachtController : Controller
    {
        private readonly FrachtDBContext _context;

        public FrachtController(FrachtDBContext context)
        {
            _context = context;
        }

        // GET: Fracht
        public async Task<IActionResult> Index()
        {
            var frachtDBContext = _context.Fracht.Include(f => f.Flüge).Include(f => f.Kunde).Include(f => f.Waren);
            return View(await frachtDBContext.ToListAsync());
        }

        // GET: Fracht/Details/5
        public async Task<IActionResult> Details(uint? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fracht = await _context.Fracht
                .Include(f => f.Flüge)
                .Include(f => f.Kunde)
                .Include(f => f.Waren)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fracht == null)
            {
                return NotFound();
            }

            return View(fracht);
        }

        // GET: Fracht/Create
        public IActionResult Create()
        {
            ViewData["FlügeId"] = new SelectList(_context.Flüge, "ID", "ID");
            ViewData["KundeId"] = new SelectList(_context.Set<Kunde>(), "Id", "Id");
            ViewData["WarenId"] = new SelectList(_context.Set<Waren>(), "Id", "Id");
            return View();
        }

        // POST: Fracht/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Volumen,FlügeId,WarenId")] Fracht fracht)
        {
            fracht.Gewicht = _context.Waren.Find(fracht.WarenId).Gewicht; //Fertig

            fracht.KundeId = _context.Waren.Find(fracht.WarenId).KundeId;
            if (ModelState.IsValid)
            {
                _context.Add(fracht);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FlügeId"] = new SelectList(_context.Flüge, "ID", "ID", fracht.FlügeId);
            ViewData["KundeId"] = new SelectList(_context.Set<Kunde>(), "Id", "Id", fracht.KundeId);
            ViewData["WarenId"] = new SelectList(_context.Set<Waren>(), "Id", "Id", fracht.WarenId);
            return View(fracht);
        }

        // GET: Fracht/Edit/5
        public async Task<IActionResult> Edit(uint? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fracht = await _context.Fracht.FindAsync(id);
            if (fracht == null)
            {
                return NotFound();
            }
            ViewData["FlügeId"] = new SelectList(_context.Flüge, "ID", "ID", fracht.FlügeId);
            ViewData["KundeId"] = new SelectList(_context.Set<Kunde>(), "Id", "Id", fracht.KundeId);
            ViewData["WarenId"] = new SelectList(_context.Set<Waren>(), "Id", "Id", fracht.WarenId);
            return View(fracht);
        }

        // POST: Fracht/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(uint id, [Bind("Id,Gewicht,Volumen,FlügeId,KundeId,WarenId")] Fracht fracht)
        {
            if (id != fracht.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fracht);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FrachtExists(fracht.Id))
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
            ViewData["FlügeId"] = new SelectList(_context.Flüge, "ID", "ID", fracht.FlügeId);
            ViewData["KundeId"] = new SelectList(_context.Set<Kunde>(), "Id", "Id", fracht.KundeId);
            ViewData["WarenId"] = new SelectList(_context.Set<Waren>(), "Id", "Id", fracht.WarenId);
            return View(fracht);
        }

        // GET: Fracht/Delete/5
        public async Task<IActionResult> Delete(uint? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fracht = await _context.Fracht
                .Include(f => f.Flüge)
                .Include(f => f.Kunde)
                .Include(f => f.Waren)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fracht == null)
            {
                return NotFound();
            }

            return View(fracht);
        }

        // POST: Fracht/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(uint id)
        {
            var fracht = await _context.Fracht.FindAsync(id);
            if (fracht != null)
            {
                _context.Fracht.Remove(fracht);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FrachtExists(uint id)
        {
            return _context.Fracht.Any(e => e.Id == id);
        }
    }
}
