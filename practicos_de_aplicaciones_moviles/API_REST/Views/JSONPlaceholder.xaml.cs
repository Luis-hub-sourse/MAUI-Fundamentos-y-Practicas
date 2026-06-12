using API_REST.Services;

namespace API_REST.Views;

public partial class JSONPlaceholder : ContentPage
{
	public JSONPlaceholder()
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
        try
        {
            base.OnAppearing();
            var service = new ApiService();
            listaPosts.ItemsSource = await service.ObtenerPostsAsync();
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