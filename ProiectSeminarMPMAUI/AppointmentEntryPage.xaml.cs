using ProiectSeminarMPMAUI.Models;

namespace ProiectSeminarMPMAUI
{
    public partial class AppointmentEntryPage : ContentPage
    {
        public AppointmentEntryPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var services = await App.Database.GetServicesAsync();

            servicePicker.ItemsSource = services;
        }


        async void OnSaveClicked(object sender, EventArgs e)
        {
            var selectedService = servicePicker.SelectedItem as Service;

            if (selectedService == null)
            {
                await DisplayAlert("Eroare", "Te rog alege un serviciu!", "OK");
                return;
            }

            var newAppointment = new Appointment
            {
                RequestDate = datePicker.Date,

                Status = AppointmentStatus.Pending, // Default Pending

                ClientID = App.CurrUserID, //gasit dupa email transmis de login

                ServiceID = selectedService.ID,

                FinishDate = datePicker.Date.AddHours(selectedService.DurationHours),


                CarID = null,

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