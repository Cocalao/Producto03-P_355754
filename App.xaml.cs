using Microsoft.Extensions.DependencyInjection;

namespace Ej03_3557548
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new ProductoPage());
        }
    }
}