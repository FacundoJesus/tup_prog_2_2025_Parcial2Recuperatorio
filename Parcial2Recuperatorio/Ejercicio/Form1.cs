using Ejercicio.Models;
using System.Runtime.Serialization.Formatters.Binary;

namespace Ejercicio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        CentroDespachos centro = new CentroDespachos();

        Repartidor camionActual;

        private void ActualizarDeposito()
        {
            lsbVerSectorCarga.Items.Clear();
            foreach (string paquete in centro.VerPaquetesEnDeposito())
            {
                lsbVerSectorCarga.Items.Add(paquete);
            }

        }

        private void ActualizarEntregas()
        {
            lsbListadoAEntregar.Items.Clear();

            foreach (string paquete in camionActual.VerPaquetesAEntregar())
            {
                lsbListadoAEntregar.Items.Add(paquete);
            }
        }

        private void btnRecibirPaquete_Click(object sender, EventArgs e)
        {
            string dni = tbDNI.Text;
            string nombre = tbNombre.Text;
            string direccion = tbDireccion.Text;
            Paquete paquete = centro.RecibirPaquete(dni, nombre, direccion);


            MessageBox.Show("Paquete recibido");

            ActualizarDeposito();

            tbDNI.Clear();
            tbNombre.Clear();
            tbDireccion.Clear();
        }


        private void btnPrepararCamion_Click(object sender, EventArgs e)
        {
            int capacidad = Convert.ToInt32(nudCapacidad.Value);

            camionActual = centro.PrepararCamion(capacidad);

            ActualizarDeposito();
            ActualizarEntregas();

            MessageBox.Show($"Camión Preparado con capacidad de {capacidad} paquetes");

            Paquete paquete = camionActual.RevisarAEntregar();
            lbDatoEntrega.Text = $"{paquete.Nombre}";

            FileStream fs = null;
            string path = $"{centro.VerCamion()}" + ".CSV";
            try
            {
                fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                centro.GenerarArchivoDeReparto(fs);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en la exportación de archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (fs != null) fs.Close();
            }
        }

        private void btnEntregarPaquete_Click(object sender, EventArgs e)
        {
            Paquete paquete = centro.DescargarCamion();

            if (paquete == null)
            {
                MessageBox.Show("No hay paquetes para Entregar");
            }

            if (camionActual != null)
            {
                ActualizarEntregas();

                lbDatoEntrega.Text = "";

                MessageBox.Show("Paquete Entregado!");
            }
            else
            {
                MessageBox.Show("Debes Preparar un camión!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            /*
            FileStream fs = null;
            try
            {
                fs = new FileStream("datos.bin",FileMode.Open,FileAccess.Read);
                #pragma warning disable SYSLIB0011
                BinaryFormatter bf = new BinaryFormatter();
                #pragma warning restore SYSLIB0011
                centro = bf.Deserialize(fs) as CentroDespachos;

            }catch(Exception ex) {
                MessageBox.Show(ex.Message,"Error al Deserializar",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (fs != null) fs.Close();
            }
            
            ActualizarDeposito();
            ActualizarEntregas();
            */
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            /*
            FileStream fs = null;
            try
            {
                fs = new FileStream("datos.bin", FileMode.Create, FileAccess.Write);
                #pragma warning disable SYSLIB0011
                BinaryFormatter bf = new BinaryFormatter();
                #pragma warning restore SYSLIB0011
                bf.Serialize(fs, centro);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al Serializar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (fs != null) fs.Close();
            }
            */
        }
    }
}
