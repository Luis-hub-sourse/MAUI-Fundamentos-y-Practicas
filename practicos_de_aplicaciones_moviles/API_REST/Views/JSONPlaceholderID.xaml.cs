using API_REST.Models;
using System.Text.Json;

namespace API_REST.Views;

public partial class JSONPlaceholderID : ContentPage
{
	public JSONPlaceholderID()
	{
		InitializeComponent();
	}
    private async void OnBuscarClicked(object sender, EventArgs e)
    {
        // Verificar internet
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Sin conexión", "Necesitás internet para cargar los datos", "OK");
            return;
        }
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                await DisplayAlertAsync("Error", "Ingresá un ID", "OK");
                return;
            }
            var http = new HttpClient();

            var response = await http.GetAsync($"https://jsonplaceholder.typicode.com/posts/{txtId.Text}");

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var post = JsonSerializer.Deserialize<Post>(json);
                lblTitulo.Text = post.Title;
                lblCuerpo.Text = post.Body;
                resultado.IsVisible = true;
            }
            else
            {
                await DisplayAlertAsync("Error", "Post no encontrado", "OK");
            }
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