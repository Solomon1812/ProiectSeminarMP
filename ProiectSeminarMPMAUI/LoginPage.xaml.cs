namespace ProiectSeminarMPMAUI; 

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // AICI vei pune logica de verificare cu API-ul mai târziu.
        // Momentan, simulăm că e totul OK. 

        Application.Current.MainPage = new AppShell();
    }
}