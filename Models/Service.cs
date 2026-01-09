using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProiectSeminarMP.Models
{
    public class Service
    {
        public int ID { get; set; }

        [Required]
        //[Display(Name = "Denumire Operatiune")]
        public string Type { get; set; }
        //exemple servicii : schimbare ulei, itp, mentenanta faruri

        [Column(TypeName = "decimal(6,2)")]
        [Range(0.01, 500)]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal Price { get; set; }

        [Display(Name = "Durată Estimată (Ore)")]
        public int DurationHours { get; set; } 

        //[Display(Name = "Descriere Detaliata")]
        public string? Description { get; set; } 

        //[Display(Name = "Link Imagine")]
        public string? ImageUrl { get; set; }

        public string NameWithPrice
        {
            get
            {
                return $"{Type} - {Price} RON";
            }
        }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
