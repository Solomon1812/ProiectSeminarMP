using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProiectSeminarMPMAUI.Models;

namespace ProiectSeminarMPMAUI.Data
{
    public interface IRestService

    {
        // Read
        Task<List<Appointment>> RefreshDataAsync();

        //Create / update
        Task SaveAppointmentAsync(Appointment item, bool isNewItem);

        // Delete
        Task DeleteAppointmentAsync(int id);


        //// GET CLIENT BY EMAIL AFTER LOGIN
        Task<Client> GetClientByEmailAsync(string email);
        //get serv list
        Task<List<Service>> GetServicesAsync();
        
    }

}

