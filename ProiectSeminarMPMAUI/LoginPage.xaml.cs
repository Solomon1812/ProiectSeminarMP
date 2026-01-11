namespace ProiectSeminarMPMAUI; 

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string email = UsernameEntry.Text;

        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert("Eroare", "Introdu un email!", "OK");
            return;
        }

        //Intrebam serverul cine e acest user
        var tempService = new ProiectSeminarMPMAUI.Data.RestService();
        var clientFound = await tempService.GetClientByEmailAsync(email);

        if (clientFound != null)
        {
            // GASIT CLIENT  SAVE DATE
            App.CurrUserEmail = clientFound.Email; 
            App.CurrUserID = clientFound.ID;      

            Application.Current.MainPage = new AppShell();
        }
        else
        {
            await DisplayAlert("Eroare", "Email ul introdus nu este in bd", "OK");
        }
    }
}