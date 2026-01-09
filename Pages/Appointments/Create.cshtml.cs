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
    public class CreateModel : PageModel
    {
        private readonly ProiectSeminarMP.Data.ProiectSeminarMPContext _context;

        public CreateModel(ProiectSeminarMP.Data.ProiectSeminarMPContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        public SelectList ServiceSelectList { get; set; } = default!;
        
        public IActionResult OnGet()
        {
            var Appointment = new Appointment();

            PopulateSelectLists(); 
            return Page();
        }

        private void PopulateSelectLists()
        {
            var services = _context.Service
                .OrderBy(s => s.Type) 
                .AsNoTracking()
                .ToList();

            ServiceSelectList = new SelectList(services, "ID", "NameWithPrice");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = User.Identity.Name;

            var clientLogat = await _context.Client.FirstOrDefaultAsync(c => c.Email == user);

            if (clientLogat == null)
            {
                clientLogat = new Client
                {
                    Email = user,
                    LastName = "User", 
                    FirstName = "Nou"
                };
                _context.Client.Add(clientLogat);
                await _context.SaveChangesAsync(); 
            }

            //client curent face programarea
            Appointment.ClientID = clientLogat.ID;

            ModelState.Remove("Appointment.Client");
            ModelState.Remove("Appointment.ClientID");
            ModelState.Remove("Appointment.Service"); // sau ServiceType, depinde cum ai numit
            ModelState.Remove("Appointment.Car");     // Masina e null la inceput
            ModelState.Remove("Appointment.Feedback");

            if (!ModelState.IsValid)
            {
                PopulateSelectLists();
                return Page();
            }

            var serviceAles = await _context.Service.FindAsync(Appointment.ServiceID);
            if (serviceAles != null)
            {
                Appointment.FinishDate = Appointment.RequestDate.AddHours(serviceAles.DurationHours);
            }

            Appointment.Status = AppointmentStatus.Pending;

            _context.Appointment.Add(Appointment);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Cererea a fost trimisa! Asteapta confirmarea service ului";
            TempData["Type"] = "success"; 

            return RedirectToPage("./Index");
        }
    }
}
