using PM2Examen.Views;

namespace PM2Examen
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            NavigationPage pagina = new NavigationPage(new PantallaInicial());
            return new Window(pagina);
        }
    }
}
