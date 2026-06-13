namespace Caracteristicas_Nativas.Views;

public partial class TextPage : ContentPage
{
	public TextPage()
	{
		InitializeComponent();
	}
    private async void OnCompartirClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMensaje.Text))
        {
            await DisplayAlertAsync("Error", "Escribí algo para compartir", "OK");
            return;
        }
        await Share.RequestAsync(new ShareTextRequest
        {
            Text = txtMensaje.Text,
            Title = "Compartir mensaje"
        });
    }
}