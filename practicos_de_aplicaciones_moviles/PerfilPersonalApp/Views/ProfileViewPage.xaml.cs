using PerfilPersonalApp.Models;
using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;
using System.IO;

namespace PerfilPersonalApp.Views;

public partial class ProfileViewPage : ContentPage
{
    private UserProfile _profile;
    public ProfileViewPage(UserProfile profile)
    {
        InitializeComponent();
        _profile = profile;
        LoadProfile();
    }
    private void LoadProfile()
    {
        // Iniciales para el avatar
        var initials = GetInitials(_profile.FullName);
        InitialsLabel.Text = initials;
        // Información básica
        NameLabel.Text = _profile.FullName;
        AgeLabel.Text = $"{_profile.Age} años";
        // Contacto
        EmailLabel.Text = _profile.Email;
        PhoneLabel.Text = string.IsNullOrEmpty(_profile.Phone) ? "No especificado" : _profile.Phone;
        CountryLabel.Text = _profile.Country;
        // Biografía
        BioLabel.Text = string.IsNullOrEmpty(_profile.Bio) ? "biografía" : _profile.Bio;
        // Género
        GenderLabel.Text = _profile.Gender;
        // Notificaciones
        NotificationsLabel.Text = _profile.AcceptsNotifications ? "Activadas" : "Desactivadas";
    }
    private string GetInitials(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return "??";
        var parts = fullName.Trim().Split(' ');
        if (parts.Length == 1)
            return parts[0].Substring(0, Math.Min(2,
            parts[0].Length)).ToUpper();
        return (parts[0][0].ToString() + parts[parts.Length - 1]
        [0].ToString()).ToUpper();
    }
    private async void OnBackToHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    private async void OnEditarClicked(object sender, EventArgs e)
    {
        var editPage = new ProfileFormPage();
        await Navigation.PushAsync(editPage);
    }

    private async void OnCambiarFotoClicked(object sender, EventArgs e)
    {
        try
        {
            // 1. Abrir la galería del celular para seleccionar una foto
            FileResult photo = await MediaPicker.Default.PickPhotoAsync();

            if (photo == null)
                return; // El usuario canceló la selección

            // 2. Definir la carpeta interna de la app donde se guardará permanentemente
            string carpetaDestino = Path.Combine(FileSystem.Current.AppDataDirectory, "FotosPerfil");

            // Crear la carpeta si no existe todavía
            if (!Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory(carpetaDestino);
            }

            // 3. Crear un nombre único para el archivo (ej. perfil_20260604.jpg) para evitar duplicados
            string extension = Path.GetExtension(photo.FileName);
            string nuevoNombreArchivo = $"perfil_actual{extension}";
            string rutaCompletaDestino = Path.Combine(carpetaDestino, nuevoNombreArchivo);

            // 4. Copiar el archivo desde la caché temporal hacia nuestra carpeta destino
            using (Stream sourceStream = await photo.OpenReadAsync())
            using (FileStream localStream = File.Create(rutaCompletaDestino))
            {
                await sourceStream.CopyToAsync(localStream);
            }

            // 5. Actualizar la interfaz visual
            FotoPerfil.Source = ImageSource.FromFile(rutaCompletaDestino);

            // TRUCO: Ocultamos las iniciales y hacemos visible el control de la imagen
            InitialsLabel.IsVisible = false;
            FotoPerfil.IsVisible = true;

            await DisplayAlert("Éxito", "Foto de perfil actualizada correctamente.", "OK");
        }
        catch (PermissionException)
        {
            await DisplayAlert("Permiso denegado", "No se puede acceder a la galería sin permisos.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo guardar la imagen: {ex.Message}", "OK");
        }
    }
}