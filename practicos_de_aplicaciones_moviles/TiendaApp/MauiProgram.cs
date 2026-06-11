using TiendaApp;
using TiendaApp.Services;
using TiendaApp.ViewModels;
using TiendaApp.Views;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder

        .UseMauiApp<App>()
        .ConfigureFonts(fonts =>
        {

            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");

        });
        // Registrar Servicios
        builder.Services.AddSingleton<IProductoService, ProductoService>();
        // Registrar ViewModels
        builder.Services.AddTransient<ProductosViewModel>();
        builder.Services.AddTransient<DetalleViewModel>();
        // Registrar Views
        builder.Services.AddTransient<ProductosPage>();
        builder.Services.AddTransient<DetallePage>();
        return builder.Build();
    }
}
