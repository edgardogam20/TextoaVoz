using TextoaVoz.View;

namespace TextoaVoz
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new TextoVozPage(); 
        }
    }
}