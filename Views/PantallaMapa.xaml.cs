using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using PM2Examen.Models;

namespace PM2Examen.Views;

public partial class PantallaMapa : ContentPage
{
    private readonly Sitio _sitio;

    public PantallaMapa(Sitio sitio)
    {
        InitializeComponent();
        _sitio = sitio;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        MostrarPin();
        await VerificarGpsAsync();
    }

    // Requisito: mostrar el punto en el mapa con un Pin con la descripcion corta de la ubicacion
    private void MostrarPin()
    {
        var ubicacionSitio = new Location(_sitio.Latitud, _sitio.Longitud);

        mapaSitio.MoveToRegion(MapSpan.FromCenterAndRadius(ubicacionSitio, Distance.FromKilometers(1)));

        var pin = new Pin
        {
            Label = _sitio.Descripcion,
            Location = ubicacionSitio,
            Type = PinType.Place
        };

        mapaSitio.Pins.Add(pin);

        // Requisito: IsShowingUser (ya esta activado en el XAML) coloca el punto del usuario en el mapa
    }

    // Requisito: detectar si el GPS esta activo
    private async Task VerificarGpsAsync()
    {
        Location ubicacionActual = await Geolocation.Default.GetLastKnownLocationAsync();

        if (ubicacionActual == null)
        {
            await DisplayAlertAsync("GPS", "El GPS parece estar inactivo, algunas funciones del mapa pueden no funcionar.", "OK");
        }
    }

    // Requisito: compartir imagen del sitio seleccionado con otras aplicaciones
    private async void OnCompartirClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrEmpty(_sitio.ImagenBase64))
            {
                await DisplayAlertAsync("Atencion", "Este sitio no tiene imagen guardada.", "OK");
                return;
            }

            byte[] bytes = Convert.FromBase64String(_sitio.ImagenBase64);
            string rutaArchivo = Path.Combine(FileSystem.CacheDirectory, $"{_sitio.Descripcion}.jpg");
            await File.WriteAllBytesAsync(rutaArchivo, bytes);

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Compartir imagen del sitio",
                File = new ShareFile(rutaArchivo)
            });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }
}
