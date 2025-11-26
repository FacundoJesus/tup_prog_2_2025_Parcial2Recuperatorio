using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio.Models
{
    public class CentroDespachos
    {
        private Queue<Paquete> deposito = new Queue<Paquete>();

        private Repartidor camion;

        public Paquete RecibirPaquete(string dni, string nombre, string direccion)
        {
            Paquete paquete = new Paquete(dni, nombre, direccion);
            deposito.Enqueue(paquete);
            return paquete; 
        }

        public Repartidor PrepararCamion(int capacidad)
        {
            camion = new Repartidor(capacidad);

            // Cargar automáticamente hasta llenar el camión o vaciar el depósito
            while (camion.TieneCapacidadDisponible() && deposito.Count > 0)
            {
                CargarCamion();
            }
            return camion;
        }

        public Paquete CargarCamion()
        {
            if(camion.TieneCapacidadDisponible() == true && deposito.Count > 0)
            {
                Paquete paquete = deposito.Dequeue();
                camion.Cargar(paquete);

                return paquete;
            }
            return null; 
        }
        
        public Paquete DescargarCamion()
        {
            Paquete paquete = null;
            if(camion.Ocupacion > 0)
            {
                paquete = camion.Descargar();
            }
            return paquete;
        }

        public void GenerarArchivoDeReparto(FileStream fs)
        {
            StreamWriter sw = null;
            try
            {
                sw = new StreamWriter(fs);
                sw.WriteLine("Documento;Nombre;Direccion"); //Escribo encabezado
                foreach (string paquete in camion.VerPaquetesAEntregar())
                {
                    sw.WriteLine(paquete);
                }
            }
            catch(Exception ex) { throw ex; }
            finally
            {
                if (sw != null) sw.Close();
            }

        }

        public string[] VerPaquetesEnDeposito()
        {
            string[] paquetesEnDeposito = new string[deposito.Count];
            int i = 0;
            foreach(Paquete p in deposito) {
                paquetesEnDeposito[i++] = p.ToString();
            }
            return paquetesEnDeposito;
        }

        public Repartidor VerCamion()
        {
            return camion;
        }

    }


}
