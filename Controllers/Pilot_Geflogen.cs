using FrachtProjekt.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace FrachtProjekt.Controllers;

public class Pilot_Geflogen : Controller
{
    private readonly FrachtDBContext _context;
    public Pilot_Geflogen(FrachtDBContext context)
    {
        _context = context;
    }
    // GET
    public async Task<IActionResult> Index()
    {
        var frachtDBContext = _context.Pilot.Include(p => p.Flugzeug);
        return View(await frachtDBContext.ToListAsync());
    }
}