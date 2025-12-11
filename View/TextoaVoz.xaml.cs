using ProyectoTextoVoz.Controller;
using ProyectoTextoVoz.Controller;
using ProyectoTextoVoz.Model;

namespace ProyectoTextoVoz.Vista
{
    public partial class TextoaVoz : ContentPage
    {
        private TextoVozController controller = new TextoVozController();

        public TextoaVoz()
        {
            InitializeComponent();
        }

        private async void OnSpeakClicked(object sender, EventArgs e)
        {
            var model = new TextoVozModel
            {
                Texto = inputText.Text,
                Volumen = 1.0f,
                Pitch = 1.0f
            };

            await controller.ReproducirTexto(model);
        }
    }
}