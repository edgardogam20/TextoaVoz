using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextoaVoz.Model
{
    public class TextoVozModel
    {
        public string Texto { get; set; }
        public float Volumen { get; set; } = 1.0f;
        public float Pitch { get; set; } = 1.0f;
        public string Idioma { get; set; } = "es"; // idioma por defecto
    }
}