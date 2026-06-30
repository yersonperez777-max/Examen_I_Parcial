using PM2Examen.Models;
using PM2Examen.Services;

namespace PM2Examen.Views;

public partial class PantallaLista : ContentPage
{
    private readonly DatabaseService _db;
    private Sitio _sitioSeleccionado;

    public PantallaLista()
    {
        InitializeComponent();
        _db = new DatabaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarSitiosAsync();
    }

    // Requisito: conectarse a SQLite para listar los sitios guardados
    private async Task CargarSitiosAsync()
    {
        List<Sitio> sitios = await _db.ObtenerSitiosAsync();
        listaSitios.ItemsSource = sitios;
        _sitioSeleccionado = null;
    }

    private void OnSitioSeleccionado(object sender, SelectionChangedEventArgs e)
    {
        _sitioSeleccionado = e.CurrentSelection.FirstOrDefault() as Sitio;
    }

    // Requisito: eliminar sitio seleccionado
    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        if (_sitioSeleccionado == null)
        {
            await DisplayAlertAsync("Atencion", "Seleccione un sitio de la lista.", "OK");
            return;
        }

        await _db.EliminarSitioAsync(_sitioSeleccionado);
        await CargarSitiosAsync();
    }

    // Requisito: ir a la ubicacion en el mapa
    private async void OnVerMapaClicked(object sender, EventArgs e)
    {
        if (_sitioSeleccionado == null)
        {
            await DisplayAlertAsync("Atencion", "Seleccione un sitio de la lista.", "OK");
            return;
        }

        await Navigation.PushAsync(new PantallaMapa(_sitioSeleccionado));
    }
}
