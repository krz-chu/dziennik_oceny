using Microsoft.Extensions.DependencyInjection;

namespace dziennik_oceny
{
    public partial class App : Application
    {
        //Inicjalizuje zasoby aplikacji i ustawia dark mode
        public App()
        {
            InitializeComponent();
            UserAppTheme = AppTheme.Dark;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}