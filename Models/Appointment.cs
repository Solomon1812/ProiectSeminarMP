using System.ComponentModel.DataAnnotations;

namespace ProiectSeminarMP.Models
{

    public enum AppointmentStatus
    {
        Pending,   // clientul a cerut, admin nu a confirmat
        Confirmed, // adminul a introdus masina
        Finished,  // lucrare gata
        Canceled   
    }
    public class Appointment
    {
        public int ID { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data Dorita")]
        public DateTime RequestedDate { get; set; } 

        [DataType(DataType.Date)]
        [Display(Name = "Data Finalizare Estimata")]
        public DateTime? EstimatedFinishDate { get; set; } // = reqDate + service duration
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending; //default


        public int ClientID { get; set; }
        public Client Client { get; set; }

        //completat de admin cand vine clientul la unitate
        public int? CarID { get; set; }
        public Car? Car { get; set; }

        public int ServiceID { get; set; }
        public Service Service { get; set; }

        public Feedback? Feedback { get; set; }

    }
}
