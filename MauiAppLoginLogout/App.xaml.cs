using Microsoft.Extensions.DependencyInjection;

namespace MauiAppLoginLogout
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);
            window.Height = 600;
            window.Width = 400;
            return window;
        }
    }
}