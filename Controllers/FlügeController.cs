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
    public class FlügeController : Controller
    {
        private readonly FrachtDBContext _context;

        public FlügeController(FrachtDBContext context)
        {
            _context = context;
        }

        // GET: Flüge
        public async Task<IActionResult> Index()
        {
            var frachtDBContext = _context.Flüge.Include(f => f.Flugzeug.Piloten);
            return View(await frachtDBContext.ToListAsync());
        }

        // GET: Flüge/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flüge = await _context.Flüge
                .Include(f => f.Flugzeug)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (flüge == null)
            {
                return NotFound();
            }

            return View(flüge);
        }

        // GET: Flüge/Create
        public IActionResult Create()
        {
            var selectedList = _context.Flugzeug.Where(x => x.Piloten.Count > 1);
            ViewData["FlugzeugId"] = new SelectList(selectedList, "Id", "Id");
            return View();
        }

        // POST: Flüge/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Start,Ziel,Dauer,FlugzeugId")] Flüge flüge)
        {
            if (ModelState.IsValid)
            {
                _context.Add(flüge);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FlugzeugId"] = new SelectList(_context.Flugzeug, "Id", "Id", flüge.FlugzeugId);
            return View(flüge);
        }

        // GET: Flüge/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flüge = await _context.Flüge.FindAsync(id);
            if (flüge == null)
            {
                return NotFound();
            }
            ViewData["FlugzeugId"] = new SelectList(_context.Flugzeug, "Id", "Id", flüge.FlugzeugId);
            return View(flüge);
        }

        // POST: Flüge/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Start,Ziel,Dauer,FlugzeugId")] Flüge flüge)
        {
            if (id != flüge.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(flüge);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FlügeExists(flüge.ID))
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
            ViewData["FlugzeugId"] = new SelectList(_context.Flugzeug, "Id", "Id", flüge.FlugzeugId);
            return View(flüge);
        }

        // GET: Flüge/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flüge = await _context.Flüge
                .Include(f => f.Flugzeug)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (flüge == null)
            {
                return NotFound();
            }

            return View(flüge);
        }

        // POST: Flüge/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var flüge = await _context.Flüge.FindAsync(id);
            if (flüge != null)
            {
                _context.Flüge.Remove(flüge);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FlügeExists(int id)
        {
            return _context.Flüge.Any(e => e.ID == id);
        }
    }
}
