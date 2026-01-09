using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectSeminarMP.Data;
using ProiectSeminarMP.Models;

namespace ProiectSeminarMP.Pages.Cars
{
    public class IndexModel : PageModel
    {
        private readonly ProiectSeminarMP.Data.ProiectSeminarMPContext _context;

        public IndexModel(ProiectSeminarMP.Data.ProiectSeminarMPContext context)
        {
            _context = context;
        }

        public IList<Car> Car { get; set; } = default!;

        public int? CurrentClientID { get; set; }

        public async Task OnGetAsync(int? ID)
        {
            var query = _context.Car
                .Include(c => c.Client)
                .AsQueryable();

            if (ID.HasValue)
            {
                // FILTRARE DOAR MASINILE CLIENTULUI TRANSMIS
                query = query.Where(c => c.ClientID == ID);

                CurrentClientID = ID;
            }

            Car = await query.ToListAsync();
        }
    }
    
    
}
