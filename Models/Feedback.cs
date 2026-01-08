using System.ComponentModel.DataAnnotations;

namespace ProiectSeminarMP.Models
{
    public class Feedback
    {
        public int ID { get; set; }

        [StringLength(200)]
        public string? Comment { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DatePosted { get; set; }


        public int? AppointmentID { get; set; }
        public Appointment? Appointment { get; set; }
    }
}
