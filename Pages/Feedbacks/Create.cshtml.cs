using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProiectSeminarMP.Data;
using ProiectSeminarMP.Models;

namespace ProiectSeminarMP.Pages.Feedbacks
{
    public class CreateModel : PageModel
    {
        private readonly ProiectSeminarMP.Data.ProiectSeminarMPContext _context;

        public CreateModel(ProiectSeminarMP.Data.ProiectSeminarMPContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int? AppointmentID { get; set; }

        public IActionResult OnGet()
        {
            //ia apptID din URL
            if (AppointmentID != null)
            {
                Feedback = new Feedback { AppointmentID = AppointmentID };
            }

            ViewData["AppointmentID"] = new SelectList(_context.Appointment, "ID", "ID");
            return Page();
        }

        [BindProperty]
        public Feedback Feedback { get; set; } = default!;


        public async Task<IActionResult> OnPostAsync()
        {
            Feedback.DatePosted = DateTime.Now;

            ModelState.Remove("Feedback.DatePosted");
            ModelState.Remove("Feedback.Appointment");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Feedback.Add(Feedback);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Appointments/Index");
        }
    }
}
