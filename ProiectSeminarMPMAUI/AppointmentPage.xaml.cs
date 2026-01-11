using ProiectSeminarMPMAUI.Models;

namespace ProiectSeminarMPMAUI
{
    public partial class AppointmentPage : ContentPage
    {
        public AppointmentPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // fetch date
            var appointments = await App.Database.GetAppointmentsAsync();

            if (appointments == null)
            {
                await DisplayAlert("Eroare", "broken", "OK");
            }
            else if (appointments.Count == 0)
            {
                await DisplayAlert("Info", "conex ok lista goala", "OK");
            }
            else
            {
                await DisplayAlert("Succes", $"am gasit {appointments.Count} programari", "OK");
            }

            listView.ItemsSource = appointments;
        }

        async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AppointmentEntryPage());
        }
    }
}