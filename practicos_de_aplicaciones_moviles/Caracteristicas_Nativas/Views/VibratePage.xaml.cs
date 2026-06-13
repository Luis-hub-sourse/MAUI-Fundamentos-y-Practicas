namespace Caracteristicas_Nativas.Views;

public partial class VibratePage : ContentPage
{
	public VibratePage()
	{
		InitializeComponent();
	}
    private void OnVibrarClicked(object sender, EventArgs e)
    {
        try
        {
            Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
            lblEstado.Text = " ¡Vibró!";
        }
        catch (Exception ex)
        {
            lblEstado.Text = $"Error: {ex.Message}";
        }
    }
    private async void OnCopiarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCopiar.Text))
        {
            await DisplayAlertAsync("Error", "Escribí algo para copiar", "OK");
            return;
        }
        await Clipboard.SetTextAsync(txtCopiar.Text);
        lblEstado.Text = " ¡Copiado al portapapeles!";
    }
}