using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectSeminarMPMAUI.Models
{
    public class Feedback
    {
        public int ID { get; set; }

        public string? Comment { get; set; }

        public int Rating { get; set; }

        public DateTime DatePosted { get; set; }


        public int? AppointmentID { get; set; }
        public Appointment? Appointment { get; set; }
    }
}
