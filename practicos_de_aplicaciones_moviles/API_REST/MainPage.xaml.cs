using API_REST.Views;

namespace API_REST
{   public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void BtnUsuarios_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ListaUsuarios());
        }

        private async void BtnPost_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new JSONPlaceholder());
        }

        private async void BtnPostID_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new JSONPlaceholderID());
        }
    }
}
