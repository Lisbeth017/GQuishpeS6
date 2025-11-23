using GQuishpeS6.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace GQuishpeS6.Views;

public partial class VistaEstudiante : ContentPage
{
	private const string URL = "http://192.168.100.15/moviles/westudiante.php";
	private readonly HttpClient cliente = new HttpClient();
	private ObservableCollection<Estudiante> _Estudiante;

	public async void mostrar()
	{
		var content = await cliente.GetStringAsync(URL);//get 
		List<Estudiante> lista = JsonConvert.DeserializeObject<List<Estudiante>>(content);
		_Estudiante  = new ObservableCollection<Estudiante>();
        lvEstudiantes.ItemsSource = lista;
	}
    public VistaEstudiante()
	{
		InitializeComponent();
		mostrar();
	}
}