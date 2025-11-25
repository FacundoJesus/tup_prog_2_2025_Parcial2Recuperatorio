using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio.Models
{
    public class Paquete
    {
        public string Documento { get; set; }
        public string Nombre { get; set; }
        public string Direccion {  get; set; }

        public Paquete(string doc, string nombre, string direccion)
        {
            this.Documento = doc;
            this.Nombre = nombre;
            this.Direccion = direccion;
        }

        public override string ToString()
        {
            return $"{this.Documento};{this.Nombre};{this.Direccion}";
        }
    }
}
