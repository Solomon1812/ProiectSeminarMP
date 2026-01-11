using ProiectSeminarMPMAUI.Data;

namespace ProiectSeminarMPMAUI
{
    public partial class App : Application
    {
        public static AppointmentDatabase Database { get; private set; }
        public static string CurrUserEmail { get; set; } = "";
        public static int CurrUserID { get; set; } = 0;

        public App()
        {
            InitializeComponent();

            Database = new AppointmentDatabase(new RestService());

            MainPage = new LoginPage(); //incepe cu login page mAINPAGE()
        }
    }
}