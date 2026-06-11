using TareasApp.Models;
using TareasApp.Services;
namespace TareasApp;

public partial class MainPage : ContentPage
{
    private DatabaseService _db;
    public MainPage()
    {
        InitializeComponent();
        _db = new DatabaseService();
    }

    // Cargar tareas al aparecer la página
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarTareas();
    }

    // Cargar la lista desde la base de datos
    private async Task CargarTareas()
    {
        var tareas = await _db.ObtenerTareasAsync();
        listaTareas.ItemsSource = tareas;
    }

    // Agregar nueva tarea
    private async void OnAgregarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNuevaTarea.Text))
        {
            await DisplayAlertAsync("Error", "Escribí el nombre de la tarea", "OK");
            return;
        }
        var nuevaTarea = new Tarea
        {
            Titulo = txtNuevaTarea.Text,
            Completada = false
        };
        await _db.AgregarTareaAsync(nuevaTarea);
        txtNuevaTarea.Text = "";
        await CargarTareas();
    }

    // Marcar tarea como completada
    private async void OnTareaCompletadaChanged(object sender,
    CheckedChangedEventArgs e)
    {
        var checkbox = sender as CheckBox;
        var tarea = checkbox?.BindingContext as Tarea;
        if (tarea != null)
        {
            tarea.Completada = e.Value;
            await _db.ActualizarTareaAsync(tarea);
        }
    }

    // Eliminar tarea
    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var tarea = button?.BindingContext as Tarea;
        if (tarea != null)
        {
            bool confirmar = await DisplayAlertAsync("Eliminar", $"¿Eliminar '{tarea.Titulo}'?", "Sí", "No");

            if (confirmar)
            {

                await _db.EliminarTareaAsync(tarea);
                await CargarTareas();

            }
        }
    }
}
