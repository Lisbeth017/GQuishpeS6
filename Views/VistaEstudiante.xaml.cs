using GQuishpeS6.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace GQuishpeS6.Views;

public partial class VistaEstudiante : ContentPage
{
    private const string URL = "http://10.2.3.103/moviles/westudiante.php";
    private readonly HttpClient cliente = new HttpClient();

    public VistaEstudiante()
    {
        InitializeComponent();
        mostrar();
    }
     protected override void OnAppearing()
    {
        base.OnAppearing();
        mostrar();   
    }
    public async void mostrar()
    {
        var json = await cliente.GetStringAsync(URL);
        var lista = JsonConvert.DeserializeObject<List<Estudiante>>(json);
        lvEstudiantes.ItemsSource = lista;
    }

    private async void btnAgregar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new VistaAgregarEstudiante());
    }

    private async void lvEstudiantes_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Estudiante est)
        {
            await Navigation.PushAsync(new VistaEditarEstudiante(est));
        }
    }
}