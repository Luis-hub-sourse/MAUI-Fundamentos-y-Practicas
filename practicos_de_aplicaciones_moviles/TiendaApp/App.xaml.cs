using TiendaApp;

namespace TiendaApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Usar Dependency Injection para crear MainPage
            MainPage = new AppShell();
        }
    }
}