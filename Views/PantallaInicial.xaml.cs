using PM2Examen.Models;
using PM2Examen.Services;

namespace PM2Examen.Views;

public partial class PantallaInicial : ContentPage
{
    private readonly DatabaseService _db;
    private string _imagenBase64;

    public PantallaInicial()
    {
        InitializeComponent();
        _db = new DatabaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ObtenerUbicacionAsync();
    }

    // Requisito: obtener la latitud y longitud automaticamente
    private async Task ObtenerUbicacionAsync()
    {
        try
        {
            Location ubicacion = await Geolocation.Default.GetLocationAsync(
                new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));

            if (ubicacion == null)
            {
                // Requisito: si el GPS esta inactivo mostrar alerta respectiva
                await DisplayAlertAsync("GPS desactivado", "Active el GPS para poder registrar el sitio.", "OK");
                entryLatitud.Text = string.Empty;
                entryLongitud.Text = string.Empty;
                return;
            }

            entryLatitud.Text = ubicacion.Latitude.ToString();
            entryLongitud.Text = ubicacion.Longitude.ToString();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error de ubicacion", ex.Message, "OK");
        }
    }

    // Requisito: tomar imagen del sitio en donde se encuentre
    private async void OnTomarFotoClicked(object sender, EventArgs e)
    {
        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                await DisplayAlertAsync("No disponible", "Este dispositivo no soporta camara.", "OK");
                return;
            }

            FileResult foto = await MediaPicker.Default.CapturePhotoAsync();
            if (foto == null) return;

            using Stream stream = await foto.OpenReadAsync();
            using MemoryStream memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            byte[] bytes = memoryStream.ToArray();

            _imagenBase64 = Convert.ToBase64String(bytes);
            imgSitio.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnAgregarClicked(object sender, EventArgs e)
    {
        // Requisito: validaciones respectivas al input de usuario
        if (string.IsNullOrWhiteSpace(entryDescripcion.Text))
        {
            await DisplayAlertAsync("Validacion", "Ingrese la descripcion del sitio.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(entryLatitud.Text) || string.IsNullOrWhiteSpace(entryLongitud.Text))
        {
            await DisplayAlertAsync("Validacion", "No se pudo obtener la ubicacion, active el GPS.", "OK");
            return;
        }

        if (string.IsNullOrEmpty(_imagenBase64))
        {
            await DisplayAlertAsync("Validacion", "Debe tomar una foto del sitio.", "OK");
            return;
        }

        var sitio = new Sitio
        {
            Descripcion = entryDescripcion.Text,
            Latitud = double.Parse(entryLatitud.Text),
            Longitud = double.Parse(entryLongitud.Text),
            ImagenBase64 = _imagenBase64
        };

        await _db.GuardarSitioAsync(sitio);
        await DisplayAlertAsync("Listo", "Sitio guardado correctamente.", "OK");

        // Limpiar el formulario despues de guardar
        entryDescripcion.Text = string.Empty;
        imgSitio.Source = null;
        _imagenBase64 = null;
    }

    private async void OnListaSitiosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PantallaLista());
    }
}
