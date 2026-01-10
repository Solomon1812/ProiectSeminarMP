using ProiectSeminarMPMAUI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProiectSeminarMPMAUI.Data
{
    public class AppointmentDatabase
    {
        IRestService restService;

        public AppointmentDatabase(IRestService service)
        {
            restService = service;
        }

        // Read
        public Task<List<Appointment>> GetAppointmentsAsync()
        {
            return restService.RefreshDataAsync();
        }

        // Create/Update
        public Task SaveAppointmentAsync(Appointment item, bool isNewItem = true)
        {
            return restService.SaveAppointmentAsync(item, isNewItem);
        }


        // Delete
        public Task DeleteAppointmentAsync(Appointment item)
        {
            return restService.DeleteAppointmentAsync(item.ID);
        }
    }
}