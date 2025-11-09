using Microsoft.Maui.Controls;
using HistoricoTela.Views;

namespace HistoricoTela
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new MainPage());
        }
    }
}
