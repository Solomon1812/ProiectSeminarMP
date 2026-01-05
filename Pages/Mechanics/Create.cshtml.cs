using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProiectSeminarMP.Data;
using ProiectSeminarMP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProiectSeminarMP.Pages.Mechanics
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ProiectSeminarMP.Data.ProiectSeminarMPContext _context;

        public CreateModel(ProiectSeminarMP.Data.ProiectSeminarMPContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Mechanic Mechanic { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Mechanic.Add(Mechanic);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
