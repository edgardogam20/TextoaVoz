using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Media;
using ProyectoTextoVoz.Model;

namespace ProyectoTextoVoz.Controller
{
    public class TextoVozController
    {
        public async Task ReproducirTexto(TextoVozModel model)
        {
            var opciones = new SpeechOptions
            {
                Volume = model.Volumen,
                Pitch = model.Pitch
            };

            await TextToSpeech.Default.SpeakAsync(model.Texto, opciones);
        }
    }
}