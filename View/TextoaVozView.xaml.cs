using TextoaVoz.Controller;
using TextoaVoz.Model;

namespace TextoaVoz.View
{
    public partial class TextoVozPage : ContentPage
    {
        private Controller.TextoVozController controller = new Controller.TextoVozController();

        public TextoVozPage()
        {
            InitializeComponent(); // ahora sí existe
        }

        private async void OnSpeakClicked(object sender, EventArgs e)
        {
            var model = new Model.TextoVozModel
            {
                Texto = inputText.Text,
                Volumen = 1.0f,
                Pitch = 1.0f
            };

            await controller.ReproducirTexto(model);
        }
    }
}