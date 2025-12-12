using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Media;
using TextoaVoz.Model;
using Microsoft.Maui.Media;

namespace TextoaVoz.Controller
{
    public class TextoVozController
    {
        public async Task ReproducirTexto(TextoVozModel model)
        {
            var locales = await TextToSpeech.Default.GetLocalesAsync();
            var locale = locales.FirstOrDefault(l => l.Language.StartsWith(model.Idioma));

            var opciones = new SpeechOptions
            {
                Volume = model.Volumen,
                Pitch = model.Pitch,
                Locale = locale
            };

            await TextToSpeech.Default.SpeakAsync(model.Texto, opciones);
        }
    }
}