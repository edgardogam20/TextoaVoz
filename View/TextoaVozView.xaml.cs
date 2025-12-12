using TextoaVoz.Controller;
using TextoaVoz.Model;

namespace TextoaVoz.View
{
    public partial class TextoVozPage : ContentPage
    {
        private TextoVozController controller = new TextoVozController();

        public TextoVozPage()
        {
            InitializeComponent();
        }

        private async void OnSpeakClicked(object sender, EventArgs e)
        {
            var idiomaSeleccionado = languagePicker.SelectedItem?.ToString() ?? "es";

            var model = new TextoVozModel
            {
                Texto = inputText.Text,
                Volumen = 1.0f,
                Pitch = 1.0f,
                Idioma = idiomaSeleccionado
            };

            await controller.ReproducirTexto(model);
        }
    }
}