using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FrachtProjekt.Models;

namespace FrachtProjekt.Models
{
    public class FrachtDBContext : DbContext
    {
        public FrachtDBContext (DbContextOptions<FrachtDBContext> options)
            : base(options)
        {
        }

        public DbSet<FrachtProjekt.Models.Flugzeug> Flugzeug { get; set; } = default!;
        public DbSet<FrachtProjekt.Models.Flüge> Flüge { get; set; } = default!;
        public DbSet<FrachtProjekt.Models.Fracht> Fracht { get; set; } = default!;
        public DbSet<FrachtProjekt.Models.Kunde> Kunde { get; set; } = default!;
        public DbSet<FrachtProjekt.Models.Pilot> Pilot { get; set; } = default!;
        public DbSet<FrachtProjekt.Models.Waren> Waren { get; set; } = default!;
    }
}
