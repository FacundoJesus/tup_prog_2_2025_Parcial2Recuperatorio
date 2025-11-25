using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio.Models
{
    public class Repartidor
    {
        public int Capacidad { get; set; }
        public int Ocupacion { get { return entregas.Count; } } 
        //En vez de hacer Ocupacion++ cuando cargo o Ocupacion-- cuando descargo.

        private Stack<Paquete> entregas = new Stack<Paquete>();

        public Repartidor(int capacidad)
        {
            this.Capacidad = capacidad;
        }

        public Paquete RevisarAEntregar()
        {
            Paquete p = null;
            if(entregas.Count > 0)
            {
                p = entregas.Peek();
            }
            return p;
        }

        public void Cargar(Paquete unPaquete)
        {
            if(entregas.Count < this.Capacidad)
            {
                entregas.Push(unPaquete);
            }
            else
            {
                throw new Exception("Capacidad no disponible");
            }
        }

        public Paquete Descargar()
        {
            Paquete p = null;
            if(entregas.Count > 0)
            {
                p = entregas.Pop();
            }
            return p;
        }

        public bool TieneCapacidadDisponible()
        {
            bool tieneCapacidad = false;
            if(entregas.Count < this.Capacidad)
            {
                tieneCapacidad = true;
            }
            return tieneCapacidad;
        }

        public string[] VerPaquetesAEntregar()
        {
            string[] paquetes = new string[entregas.Count];
            int i = 0;
            foreach(Paquete p in entregas) {
                paquetes[i++] = p.ToString();
            }
            return paquetes;
        }
    }
}
