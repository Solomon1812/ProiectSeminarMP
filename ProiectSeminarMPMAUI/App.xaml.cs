using ProiectSeminarMPMAUI.Data;

namespace ProiectSeminarMPMAUI
{
    public partial class App : Application
    {
        public static AppointmentDatabase Database { get; private set; }

        public App()
        {
            InitializeComponent();

            Database = new AppointmentDatabase(new RestService());

            MainPage = new LoginPage(); //incepe cu login page mAINPAGE()
        }
    }
}