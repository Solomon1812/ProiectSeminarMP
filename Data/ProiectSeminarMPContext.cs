using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProiectSeminarMP.Models;

namespace ProiectSeminarMP.Data
{
    public class ProiectSeminarMPContext : DbContext
    {
        public ProiectSeminarMPContext (DbContextOptions<ProiectSeminarMPContext> options)
            : base(options)
        {
        }

        public DbSet<ProiectSeminarMP.Models.Car> Car { get; set; } = default!;
        public DbSet<ProiectSeminarMP.Models.Service> Service { get; set; } = default!;
        public DbSet<ProiectSeminarMP.Models.Client> Client { get; set; } = default!;
        public DbSet<ProiectSeminarMP.Models.Appointment> Appointment { get; set; } = default!;
        public DbSet<ProiectSeminarMP.Models.Feedback> Feedback { get; set; } = default!;
    }
}
