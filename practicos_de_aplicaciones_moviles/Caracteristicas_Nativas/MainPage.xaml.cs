using Caracteristicas_Nativas.Views;

namespace Caracteristicas_Nativas
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void BtnGPS_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new GPSPage());
        }

        private async void BtnFotos_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new FotoPage());
        }

        private async void BtnCompartirTexto_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TextPage());
        }

        private async void BtnWiFi_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new WiFiPage());
        }

        private async void BtnVibrate_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VibratePage());
        }
    }
}
