using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectSeminarMP.Data;
using ProiectSeminarMP.Models;

namespace ProiectSeminarMP.Pages.Mechanics
{
    public class IndexModel : PageModel
    {
        private readonly ProiectSeminarMP.Data.ProiectSeminarMPContext _context;

        public IndexModel(ProiectSeminarMP.Data.ProiectSeminarMPContext context)
        {
            _context = context;
        }

        public IList<Mechanic> Mechanic { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Mechanic = await _context.Mechanic.ToListAsync();
        }
    }
}
