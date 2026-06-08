using CatalogoProductos.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CatalogoProductos
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }

        /*protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }*/
    }
}