using System.ComponentModel.DataAnnotations;

namespace ProiectSeminarMP.Models
{
    public class Mechanic
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Nume Mecanic")]
        public string Name { get; set; }

        public string Job { get; set; }
        // specializari : electric, mecanic, tinichigiu, aliiere

        //mecanic - programari 1_M 
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
