namespace Caracteristicas_Nativas.Views;

public partial class FotoPage : ContentPage
{
    public FotoPage()
    {
        InitializeComponent();
    }

    private async void OnSacarFotoClicked(object sender, EventArgs e)
    {
        try
        {
            if (!MediaPicker.IsCaptureSupported)
            {
                await DisplayAlertAsync("Error", "Este dispositivo no tiene cámara", "OK");
                return;
            }
            var photo = await MediaPicker.CapturePhotoAsync();
            if (photo != null)
                imgFoto.Source = ImageSource.FromFile(photo.FullPath);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }
    private async void OnElegirGaleriaClicked(object sender, EventArgs e)
    {
        try
        {
            var photos = await MediaPicker.PickPhotosAsync();
            var first = photos?.FirstOrDefault();
            if (first != null)
                imgFoto.Source = ImageSource.FromFile(first.FullPath);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }
}