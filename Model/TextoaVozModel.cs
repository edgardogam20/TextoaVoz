using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTextoVoz.Model
{
    public class TextoVozModel
    {
        public string Texto { get; set; }
        public float Volumen { get; set; } = 1.0f;
        public float Pitch { get; set; } = 1.0f;
    }
}
