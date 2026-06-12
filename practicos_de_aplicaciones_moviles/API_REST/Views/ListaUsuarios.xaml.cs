namespace API_REST.Views;

public partial class ListaUsuarios : ContentPage
{
	public ListaUsuarios()
	{
		InitializeComponent();
	}
    protected override async void OnAppearing()
    {
        // Verificar internet
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Sin conexión", "Necesitás internet para cargar los datos", "OK");
            return;
        }
        try {
            base.OnAppearing();
            var service = new Services.ApiUsuarioService();
            listaUsuarios.ItemsSource = await service.ObtenerUsuariosAsync();
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync("Error", "No se pudo conectar con el servidor", "OK");
        }
        catch (TaskCanceledException)
        {
            await DisplayAlertAsync("Timeout", "La petición tardó demasiado", "OK");
        }
    }
}