using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectSeminarMPMAUI.Models
{
    public class Service
    {
        public int ID { get; set; }

        public string Type { get; set; }
        //exemple servicii : schimbare ulei, itp, mentenanta faruri

        
        public decimal Price { get; set; }

        
        public int DurationHours { get; set; }

        
        public string? Description { get; set; }

        
        public string? ImageUrl { get; set; }

        public string NameWithPrice
        {
            get
            {
                return $"{Type} - {Price} RON";
            }
        }

        public string TypeAndDurationHours
        {
            get
            {
                return $"{Type} - {DurationHours} H";
            }
        }

        public ICollection<Appointment>? Appointments { get; set; }

    }
}
