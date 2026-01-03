using System.ComponentModel.DataAnnotations;

namespace ProiectSeminarMP.Models
{
    public class Appointment
    {
        public int ID { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public string? Status { get; set; }
        // finalizat, in lucru, neinceput


        //fiecare programare are 1 masina, 1 mecanic, 1 serviciu
        public int? CarID { get; set; }
        public Car? Car { get; set; }

        public int? MechanicID { get; set; }
        public Mechanic? Mechanic { get; set; }

        public int? ServiceID { get; set; }
        public Service? Service { get; set; }

    }
}
