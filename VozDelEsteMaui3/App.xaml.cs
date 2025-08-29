using Microsoft.Extensions.DependencyInjection;
using VozDelEsteMaui3.Servicios.Interfaces;
using VozDelEsteMaui3.Vistas;

namespace VozDelEsteMaui3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var loginPage = activationState.Context.Services.GetRequiredService<Login>();
            return new Window(loginPage);
        }

        public void ReiniciarApp()
        {
            Shell.Current.GoToAsync(nameof(Login));
        }
    }
}