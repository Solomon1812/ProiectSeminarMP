using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectSeminarMPMAUI.Models
{
    public class Car
    {
        public int ID { get; set; }

        
        public string Brand { get; set; } // BMW

        
        public string Model { get; set; } // Seria 3

        
        public string PlateNumber { get; set; } // CJ00XYZ

        
        public string VIN { get; set; }

        //client FK
        public int? ClientID { get; set; }
        public Client? Client { get; set; }

        //masina - programare 1-M 
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
