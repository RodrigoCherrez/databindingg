using DataBinding.Coleccion.Models;

namespace DataBinding.Coleccion.Views;

public partial class MainPage : ContentPage
{
	private List<OrigenDePaquete> _Origenes;
	public MainPage()
	{
		InitializeComponent();
        OrigenDePaquete? origenseleccionado = null;
		_Origenes = new List<OrigenDePaquete> ();
		cargardatos();
     if (_Origenes.Count > 0)
        {
            origenseleccionado = _Origenes[0];
        }
        OrigenesListView.ItemsSource = _Origenes;
        OrigenesListView.SelectedItem = origenseleccionado; 
    }
    private void cargardatos() 
	{
		
		_Origenes.Add (new OrigenDePaquete 
		{ 
			Nombre = "nuget.org",
			Origen = "https://api.nuget.org/v3/index.json",
			EstaHbailitado = false,
		});
        _Origenes.Add(new OrigenDePaquete
        {
            Nombre = "Microsoft Visual Studio Offline Packages",
            Origen = @"C:\Program Files (x86)\Microsoft sdwS\NuGetPackages",
            EstaHbailitado = false,
        });
    }

    private void OnAgregarButton_Clicked(object sender, EventArgs e)
    {
		_Origenes.Add(new OrigenDePaquete
		{ 
		Nombre = "Origen del paquete",
		Origen = "URL o ruta del origen del paquete",
		EstaHbailitado = false,
		});
		OrigenesListView.ItemsSource = null;
		OrigenesListView.ItemsSource = _Origenes;
    }

    private void OnDeleteButton_Clicked(object sender, EventArgs e)
    {

        OrigenDePaquete seleccionado =
            (OrigenDePaquete)OrigenesListView.SelectedItem;

        if (seleccionado != null)
        {
            var indice = _Origenes.IndexOf(seleccionado);
            OrigenDePaquete? origenseleccionado;         //el signo ? = asepta null
            if (_Origenes.Count > 1)
            {
                //hay mas de un elemento

                if (indice < _Origenes.Count - 1)
                {
                    //El elemento seleccionado no es el ultimo
                    origenseleccionado = _Origenes[indice + 1];
                }
                else
                {
                    //El elemento seleccionado es el ultimo 
                    origenseleccionado = _Origenes[indice - 1];
                }
            }
            else
            {
                //Solo hay un elemento
                origenseleccionado = null;
            }

            _Origenes.Remove(seleccionado);
            OrigenesListView.ItemsSource = null;
            OrigenesListView.ItemsSource = _Origenes;
            OrigenesListView.SelectedItem = origenseleccionado;

            ActualizarCamposDeEntrada();


        }
    }

    private void ActualizarCamposDeEntrada()
    {
        var origen = OrigenesListView.SelectedItem as OrigenDePaquete;
        if (origen != null)
        {
            NombreEntry.Text = origen.Nombre;
            OrigenEntry.Text = origen.Origen;
        }
        else
        {
            NombreEntry.Text = string.Empty;
            OrigenEntry.Text = string.Empty;
        }
    }

    private void OrigenesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
			OrigenDePaquete origenSeleccionado = 
            (OrigenDePaquete) OrigenesListView.SelectedItem;
        if (origenSeleccionado != null)
        {
            NombreEntry.Text = origenSeleccionado.Nombre;
            OrigenEntry.Text = origenSeleccionado.Origen;
        }
        else 
        {   NombreEntry.Text = string.Empty; 
            OrigenEntry.Text = string.Empty; 
        }
            
    }

    private void OnActualizarButton_Clicked(object sender, EventArgs e)
    {
        OrigenDePaquete? origenseleccionado =
            OrigenesListView.SelectedItem as OrigenDePaquete;
        if (origenseleccionado != null)
        {
            origenseleccionado.Nombre = NombreEntry.Text;
            origenseleccionado.Origen = NombreEntry.Text;
            OrigenesListView.ItemsSource = null;
            OrigenesListView.ItemsSource = _Origenes;
            OrigenesListView.SelectedItem = origenseleccionado;
        }
    }
}