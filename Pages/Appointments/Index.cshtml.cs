using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectSeminarMP.Data;
using ProiectSeminarMP.Models;

namespace ProiectSeminarMP.Pages.Appointments
{
    public class IndexModel : PageModel
    {
        private readonly ProiectSeminarMP.Data.ProiectSeminarMPContext _context;

        public IndexModel(ProiectSeminarMP.Data.ProiectSeminarMPContext context)
        {
            _context = context;
        }

        public IList<Appointment> Appointment { get;set; } = default!;

        public async Task OnGetAsync()
        {
            var query = _context.Appointment
                .Include(a => a.Car)
                .Include(a => a.Service)
                .Include(a => a.Client)
                .Include(a => a.Feedback) 
                .AsQueryable();

            // Daca userul NU este Admin, ii aratam doar programarile lui
            if (!User.IsInRole("Admin") && User.Identity.Name != "Admin1@gmail.com")
            {
                query = query.Where(a => a.Client.Email == User.Identity.Name);
            }

            
            Appointment = await query.OrderByDescending(a => a.RequestDate).ToListAsync();
        }
    }
}
