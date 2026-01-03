using System.ComponentModel.DataAnnotations;

namespace ProiectSeminarMP.Models
{
    public class Service
    {
        public int ID { get; set; }

        [Required]
        //[Display(Name = "Denumire Operatiune")]
        public string Type { get; set; }
        //exemple servicii : schimbare ulei, itp, mentenanta faruri

        [Required]
        [Range(1, 10000)]
        public decimal Price { get; set; }

        //[Display(Name = "Descriere Detaliata")]
        public string? Description { get; set; } 

        //[Display(Name = "Link Imagine")]
        public string? ImageUrl { get; set; } 

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
