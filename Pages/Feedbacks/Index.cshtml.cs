using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectSeminarMP.Data;
using ProiectSeminarMP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ProiectSeminarMP.Pages.Feedbacks
{
    public class IndexModel : PageModel
    {
        private readonly ProiectSeminarMP.Data.ProiectSeminarMPContext _context;

        public IndexModel(ProiectSeminarMP.Data.ProiectSeminarMPContext context)
        {
            _context = context;
        }

        public IList<Feedback> Feedback { get;set; } = default!;

        public async Task OnGetAsync()
        {
            var query = _context.Feedback
                .Include(f => f.Appointment)
                .ThenInclude(a => a.Client) 
                .AsQueryable();

            // Daca userul NU este Admin, ii aratam doar recenziile lui
            if (!User.IsInRole("Admin") && User.Identity.Name != "Admin1@gmail.com")
            {
                query = query.Where(f => f.Appointment.Client.Email == User.Identity.Name);
            }

            Feedback = await query.ToListAsync();

        }
    }
}
