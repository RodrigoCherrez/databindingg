using DataBinding.Coleccion.Models;
using System.Collections.ObjectModel;

namespace DataBinding.Coleccion.Views;

public partial class MainPage : ContentPage
{
	public ObservableCollection<OrigenDePaquete> Origenes{ get; }
    private OrigenDePaquete? _origenseleccionado = null;
    private string _nombreDelOrigen = string.Empty;
    private string _rutaDelOrigen = string.Empty;
    public OrigenDePaquete? OrigenSeleccionado
    {
        get => _origenseleccionado;
        set
        {
            if (_origenseleccionado != value) 
            {
                _origenseleccionado = value;
                OnPropertyChanged(nameof(OrigenSeleccionado));
            }
        }
    }
    public string NombreDelOrigen 
    {
        get => _nombreDelOrigen;
        set
        { 
                if (_nombreDelOrigen != value) 
            {
                _nombreDelOrigen= value;
                OnPropertyChanged(nameof(NombreDelOrigen));
            }
        }

    
    }
    public string RutaDelOrigen 
    
    {
        get => _rutaDelOrigen;
        set
        {
            if ( _rutaDelOrigen!= value) 
            
            { 
                _rutaDelOrigen= value;
                OnPropertyChanged(nameof(RutaDelOrigen));
            }
        }
    }
	public MainPage()
	{
		InitializeComponent();
        OrigenSeleccionado = null;
		Origenes = new ObservableCollection<OrigenDePaquete> ();
		cargardatos();
        BindingContext = this;
        if (Origenes.Count > 0)
        {
            OrigenSeleccionado = Origenes[0];
        }
        

    }
    private void cargardatos() 
	{
		
		Origenes.Add (new OrigenDePaquete 
		{ 
			Nombre = "nuget.org",
			Origen = "https://api.nuget.org/v3/index.json",
			EstaHabilitado = false,
		});
        Origenes.Add(new OrigenDePaquete
        {
            Nombre = "Microsoft Visual Studio Offline Packages",
            Origen = @"C:\Program Files (x86)\Microsoft sdwS\NuGetPackages",
            EstaHabilitado = false,
        });
    }

    private void OnAgregarButton_Clicked(object sender, EventArgs e)
    {
		Origenes.Add(new OrigenDePaquete
		{ 
		Nombre = "Origen del paquete",
		Origen = "URL o ruta del origen del paquete",
		EstaHabilitado = false,
		});
	    
    }

    private void OnDeleteButton_Clicked(object sender, EventArgs e)
    {

        //OrigenDePaquete seleccionado =
        //  (OrigenDePaquete)OrigenesListView.SelectedItem;

        OrigenDePaquete nuevoSeleccionado = null;
        if (nuevoSeleccionado != null)
        {
            var indice = Origenes.IndexOf(nuevoSeleccionado);
            OrigenDePaquete? origenseleccionado;         //el signo ? = asepta null
            if (Origenes.Count > 1)
            {
                //hay mas de un elemento

                if (indice < Origenes.Count - 1)
                {
                    //El elemento seleccionado no es el ultimo
                    origenseleccionado = Origenes[indice + 1];
                }
                else
                {
                    //El elemento seleccionado es el ultimo 
                    origenseleccionado = Origenes[indice - 1];
                }
            }
            else
            {
                //Solo hay un elemento
                origenseleccionado = null;
            }

            Origenes.Remove(OrigenSeleccionado);
            OrigenSeleccionado = nuevoSeleccionado;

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

       
        if (OrigenSeleccionado != null)
        {
          NombreDelOrigen = OrigenSeleccionado.Nombre;
         RutaDelOrigen = OrigenSeleccionado.Origen;
        }
        else
        {
            NombreDelOrigen = string.Empty;
            RutaDelOrigen = string.Empty;
        }

    }

    private void OnActualizarButton_Clicked(object sender, EventArgs e)
    {
        if (OrigenSeleccionado != null)
        {
            OrigenSeleccionado.Nombre = NombreDelOrigen;
            OrigenSeleccionado.Origen = RutaDelOrigen;
        }
    }
}