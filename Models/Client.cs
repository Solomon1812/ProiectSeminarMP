using ProiectSeminarMP.Models;
using System.ComponentModel.DataAnnotations;

namespace ProiectSeminarMP.Models
{
    public class Client
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Numele este obligatoriu")]
        [Display(Name = "Nume Client")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // client - masina 1-M nav prop
        public ICollection<Car>? Cars { get; set; }
    }
}
