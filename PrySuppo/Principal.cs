using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using prySuppo;

namespace PrySuppo
{
    public partial class Principal : Form
    {
        clsConexionBD clsConexionBD = new clsConexionBD();
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            clsConexionBD.ConectarBD(toolStripStatusLabelConex);
            clsConexionBD.ObtenerProximoCodigo();

            txtCodigo.Text = clsConexionBD.ObtenerProximoCodigo().ToString();

            clsConexionBD.CargarProductos(cmbProVen);
            clsConexionBD.ObtenerProximoCodigoVentas();

            TxtCodVent.Text = clsConexionBD.ObtenerProximoCodigoVentas().ToString();
            
            cboTipoReporte.Items.Add("Mostrar Venatas por Producto");
            cboTipoReporte.Items.Add("Productos con mayores Ventas");
            cboTipoReporte.SelectedIndex = 0;

            clsConexionBD.CargarProductos(CmbProductosConsul);
            cmbTablas.Items.Add("Productos");
            cmbTablas.Items.Add("Ventas");
            cmbTablas.SelectedIndex = 0;

            

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {

                clsConexionBD clsConexionBD = new clsConexionBD();
                clsConexionBD.ConectarBD(toolStripStatusLabelConex);
                clsConexionBD.AgregarProducto(Convert.ToInt32(txtCodigo.Text), Convert.ToString(txtNombre.Text), txtTime.Value);

                MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }

        }
        private void LimpiarCampos()
        {
            // 🔹 Cerramos y volvemos a abrir la conexión para refrescar los datos
            clsConexionBD.ConectarBD(toolStripStatusLabelConex);

            // 🔹 Ahora sí obtenemos el nuevo código
            txtCodigo.Text = clsConexionBD.ObtenerProximoCodigo().ToString();
            txtNombre.Clear();
            // Si querés que el foco vuelva al primer campo
            txtCodigo.Focus();
            TxtCodVent.Text = clsConexionBD.ObtenerProximoCodigoVentas().ToString();
            TxtCantidad.Clear();

        }
        private bool ValidarCampos()
        {

            // Verifica el código
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Debe ingresar un código.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return false;
            }
            // Verifica el nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // Todo está completo
            return true;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Instanciás la clase donde está tu método
            clsConexionBD cls = new clsConexionBD();

            // Tomás el texto del textbox
            string nombre = txtNombreBusq.Text.Trim();

            // Llamás al método de búsqueda
            DataTable resultado = cls.BuscarProductosPorNombre(nombre);

            // Cargás el resultado en la grilla
            GridBus.DataSource = resultado;
        }
        private void BtnVentas_Click(object sender, EventArgs e)
        {
            clsConexionBD clsConexionBD = new clsConexionBD();
            clsConexionBD.ConectarBD(toolStripStatusLabelConex);
            clsConexionBD.AgregarProductoVentas(Convert.ToInt32(TxtCodVent.Text), dataFechaVentas.Value, Convert.ToString(cmbProVen.Text), Convert.ToInt32(TxtCantidad.Text));

            MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ValidarCamposVentas();

        }
        private bool ValidarCamposVentas()
        {

            // Verifica el código
            if (string.IsNullOrWhiteSpace(TxtCodVent.Text))
            {
                MessageBox.Show("Debe ingresar un código.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtCodVent.Focus();
                return false;
            }
            // Verifica la cantidad
            if (string.IsNullOrWhiteSpace(TxtCantidad.Text))
            {
                MessageBox.Show("Debe ingresar una cantidad.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtCantidad.Focus();
                return false;
            }
            // Verifica que la modelo esté seleccionada
            if (string.IsNullOrWhiteSpace(cmbProVen.Text))
            {
                MessageBox.Show("Debe seleccionar un Producto.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProVen.Focus();
                return false;
            }
            // Todo está completo
            return true;

        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            string opcion = cboTipoReporte.SelectedItem.ToString();

            if (opcion == "Mostrar Venatas por Producto")
            {
                MostrarGrillaVentas();
            }
            else if (opcion == "Productos con mayores Ventas")
            {
                MostrarmayorStock();
            }



        }
        public void MostrarmayorStock()
        {
            using (OleDbConnection conexion = new OleDbConnection(clsConexionBD.cadenaConexion))
            {
                conexion.Open();
                string consulta = "SELECT [Id], [FechaVenta],[Producto], [Cantidad] FROM Ventas WHERE [Cantidad] > 4";
                OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dataGridConsultas.DataSource = tabla;
            }
        }

        public void MostrarTablaCompleta(string nombreTabla)
        {
            using (OleDbConnection conexion = new OleDbConnection(clsConexionBD.cadenaConexion))
            {
                string consulta = $"SELECT * FROM {nombreTabla}";

                OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);
                dgvVista.DataSource = tabla;
            }

        }
        public void MostrarGrillaVentas()
        {
            string pedido = CmbProductosConsul.Text;

            using (OleDbConnection conexion = new OleDbConnection(clsConexionBD.cadenaConexion))
            {
                string consulta = "SELECT Id, FechaVenta, Producto, Cantidad " +
                                  "FROM Ventas " +
                                  "WHERE Producto LIKE @pedido";

                using (OleDbCommand cmd = new OleDbCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@pedido", "%" + pedido + "%");

                    OleDbDataAdapter adaptador = new OleDbDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dataGridConsultas.DataSource = tabla;
                }
            }
        }

        private void Btnimp_Click(object sender, EventArgs e)
        {
            string tablaSeleccionada = cmbTablas.Text;
            MostrarTablaCompleta(tablaSeleccionada);
        }

        private void BtnVentas_Click_1(object sender, EventArgs e)
        {   if(ValidarCamposVentas())
            {
                clsConexionBD clsConexionBD = new clsConexionBD();
                clsConexionBD.ConectarBD(toolStripStatusLabelConex);
                clsConexionBD.AgregarProductoVentas(Convert.ToInt32(TxtCodVent.Text), dataFechaVentas.Value, Convert.ToString(cmbProVen.Text), Convert.ToInt32(TxtCantidad.Text));

                MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            
        }
    }

}
