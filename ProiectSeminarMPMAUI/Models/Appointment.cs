using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectSeminarMPMAUI.Models
{
    public enum AppointmentStatus
    {
        Pending,
        Confirmed,
        Finished,
        Canceled
    }

    public class Appointment
    {
        public int ID { get; set; }


        public DateTime RequestDate { get; set; }


        public DateTime? FinishDate { get; set; } // = reqDate + service duration

       
        public AppointmentStatus Status { get; set; } //default Pending


        public int? ClientID { get; set; }
        public Client? Client { get; set; }

        //completat de admin cand vine clientul la unitate
        public int? CarID { get; set; }
        public Car? Car { get; set; }

        public int? ServiceID { get; set; }
        public Service? Service { get; set; }

        public Feedback? Feedback { get; set; }
    }
}

