using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProiectSeminarMP.Data;
using ProiectSeminarMP.Models;

namespace ProiectSeminarMP.Pages.Appointments
{
    public class EditModel : PageModel
    {
        private readonly ProiectSeminarMP.Data.ProiectSeminarMPContext _context;

        public EditModel(ProiectSeminarMP.Data.ProiectSeminarMPContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        public SelectList ServiceSelectList { get; set; } = default!;

        public SelectList CarSelectList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Appointment = await _context.Appointment
                .Include(a => a.Client)
                .Include(a => a.Service)
                .Include(a => a.Car)
                .AsNoTracking() 
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Appointment == null)
            {
                return NotFound();
            }

            PopulateSelectLists();
            return Page();
        }

        private void PopulateSelectLists()
        {
            var services = _context.Service
                .OrderBy(s => s.Type)
                .AsNoTracking()
                .ToList();

            ServiceSelectList = new SelectList(services, "ID", "NameWithPrice", Appointment?.ServiceID);

            if (Appointment?.ClientID != null)
            {
                var cars = _context.Car
                    .Where(c => c.ClientID == Appointment.ClientID)
                    .OrderBy(c => c.PlateNumber)
                    .AsNoTracking()
                    .ToList();

                CarSelectList = new SelectList(cars, "ID", "PlateNumber", Appointment?.CarID);
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var appointmentToUpdate = await _context.Appointment
                .Include(a => a.Service)
                .FirstOrDefaultAsync(m => m.ID == Appointment.ID);

            if (appointmentToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Appointment>(
                appointmentToUpdate,
                "Appointment",
                a => a.RequestDate,
                a => a.ServiceID,
                a => a.CarID, // Admin poate adauga masina acum
                a => a.Status)) // Admin poate schimba statusul
            {

                var serviceAles = await _context.Service.FindAsync(appointmentToUpdate.ServiceID);
                if (serviceAles != null)
                {
                    appointmentToUpdate.FinishDate = appointmentToUpdate.RequestDate.AddHours(serviceAles.DurationHours);
                }

                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            PopulateSelectLists();
            return Page();
        }
    }
}
