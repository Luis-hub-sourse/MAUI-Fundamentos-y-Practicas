namespace CatalogoProductos.Views
{
    public partial class ConfiguracionPage : ContentPage
    {
        public ConfiguracionPage()
        {
            InitializeComponent();
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Configuración", "Cambios guardados correctamente.", "Aceptar");
        }
    }
}