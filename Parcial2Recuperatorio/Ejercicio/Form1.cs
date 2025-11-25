using Ejercicio.Models;

namespace Ejercicio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        CentroDespachos centro = new CentroDespachos();

        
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
            //foreach()
        }

        private void btnRecibirPaquete_Click(object sender, EventArgs e)
        {
            string dni = tbDNI.Text;
            string nombre = tbNombre.Text;
            string direccion = tbDireccion.Text;
            centro.RecibirPaquete(dni, nombre, direccion);

            MessageBox.Show("Paquete recibido");

            ActualizarDeposito();

            tbDNI.Clear();
            tbNombre.Clear();
            tbDireccion.Clear();
        }

        private void btnPrepararCamion_Click(object sender, EventArgs e)
        {
            int capacidad = Convert.ToInt32(nudCapacidad.Value);

            centro.PrepararCamion(capacidad);

            MessageBox.Show($"Camión Preparado con capacidad de {capacidad} paquetes");

            FileStream fs = null;
            string path = "paquetes_a_entregar" + ".csv";
            try
            {
                fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                centro.GenerarArchivoDeReparto(fs);
            }
            catch(Exception ex) {
                MessageBox.Show(ex.Message,"Error en la exportación de archivo",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            finally
            {
                if (fs != null) fs.Close();
            }
        }

        private void btnEntregarPaquete_Click(object sender, EventArgs e)
        {
            Paquete paquete = centro.DescargarCamion();

            lsbVerSectorCarga.Items.Remove(paquete);

            lsbVerSectorCarga.Items.Add(paquete);
        }
    }
}
