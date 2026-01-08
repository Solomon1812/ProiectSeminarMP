using ProiectSeminarMP.Models;
using System.ComponentModel.DataAnnotations;

namespace ProiectSeminarMP.Models
{
    public class Car
    {
        public int ID { get; set; }

        [Required]
        public string Brand { get; set; } // BMW

        [Required]
        public string Model { get; set; } // Seria 3

        [Required]
        [Display(Name = "Numar Inmatriculare")]
        public string PlateNumber { get; set; } // CJ00XYZ
        
        [Required]
        [Display(Name = "Numar Inmatriculare")]
        public string VIN { get; set; }

        //client FK
        public int? ClientID { get; set; }
        public Client? Client { get; set; }

        //masina - programare 1-M 
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
