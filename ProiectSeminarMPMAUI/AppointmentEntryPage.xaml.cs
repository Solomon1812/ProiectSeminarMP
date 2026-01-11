using ProiectSeminarMPMAUI.Models;

namespace ProiectSeminarMPMAUI
{
    public partial class AppointmentEntryPage : ContentPage
    {
        public AppointmentEntryPage()
        {
            InitializeComponent();
        }

        async void OnSaveClicked(object sender, EventArgs e)
        {
            var newAppointment = new Appointment
            {
                RequestDate = datePicker.Date,
                Status = AppointmentStatus.Pending, // Default Pending

                ClientID = App.CurrUserID, //gasit dupa email transmis de login

                CarID = null,
                ServiceID = null
            };

            //sent to API
            await App.Database.SaveAppointmentAsync(newAppointment);


            await Navigation.PopAsync();
        }

        async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}