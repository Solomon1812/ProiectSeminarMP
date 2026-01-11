using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectSeminarMPMAUI.Models
{
    public class Client
    {
        public int ID { get; set; }

        
        public string? FirstName { get; set; }

        
        public string? LastName { get; set; }


        public string Email { get; set; }

        public string? Phone { get; set; }

        public string? FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }


        // client - masina 1-M nav prop
        public ICollection<Car>? Cars { get; set; }
    }
}
