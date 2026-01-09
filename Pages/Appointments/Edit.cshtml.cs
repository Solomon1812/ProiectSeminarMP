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

        public async Task<IActionResult> OnPostAsync(int? ID)
        {
            if (ID == null) return NotFound();

            // Incarcam programarea 
            var appointmentToUpdate = await _context.Appointment
                .Include(a => a.Service)
                .Include(a => a.Client)
                .Include(a => a.Car)
                .FirstOrDefaultAsync(m => m.ID == ID);

            if (appointmentToUpdate == null) return NotFound();

            appointmentToUpdate.RequestDate = Appointment.RequestDate;
            appointmentToUpdate.ServiceID = Appointment.ServiceID;

            if (User.Identity.Name != null && User.Identity.Name.Equals("Admin1@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                appointmentToUpdate.Status = Appointment.Status;
                appointmentToUpdate.CarID = Appointment.CarID;
            }

            var serviceAles = await _context.Service.FindAsync(appointmentToUpdate.ServiceID);
            if (serviceAles != null)
            {
                appointmentToUpdate.FinishDate = appointmentToUpdate.RequestDate.AddHours(serviceAles.DurationHours);
            }

            _context.Attach(appointmentToUpdate).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Appointment.Any(e => e.ID == ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");

        }
    }
}
