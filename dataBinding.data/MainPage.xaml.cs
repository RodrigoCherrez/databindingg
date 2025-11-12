using dataBinding.data.Models;

namespace dataBinding.data
{
    public partial class MainPage : ContentPage
    {


        private Contador contador;

        public MainPage()
        {
            InitializeComponent();
            contador = new Contador();
            BindingContext = contador;
        }

        private void OnContarButtonClicked(object sender, EventArgs e)
        {
            contador.Contar();
        }

        private void OnReiniciarButtonClicked(object sender, EventArgs e)
        {
            contador.Reiniciar();
        }


    }
}
