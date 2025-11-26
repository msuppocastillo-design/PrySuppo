using System;
using System.Collections.Generic;
using System.Data;

//para conexion de ACcess
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace prySuppo
{
    internal class clsConexionBD
    {
        public static string cadenaConexion = "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=../../suppo.accdb";

        OleDbConnection coneccionBaseDatos;
        OleDbCommand comandoBaseDatos;
        OleDbDataReader lectorDataReader;
       

        public string nombreBaseDeDatos;
        public string mensaje = "";

        public void ConectarBD(ToolStripStatusLabel label)
        {
            try
            {
                //coneccionBaseDatos = new SqlConnection(cadenaConexion);
                coneccionBaseDatos = new OleDbConnection(cadenaConexion);

                nombreBaseDeDatos = coneccionBaseDatos.Database;

                coneccionBaseDatos.Open();
                label.Text = "Conectado a base de datos";
                label.BackColor = System.Drawing.Color.LightBlue;
                
             
            }
            catch (Exception error)
            {

                label.Text = "Error al conectar "+ error.Message;
                label.BackColor = System.Drawing.Color.LightBlue;
            }     

        }
        public void CargarProductos(ComboBox categoria)
        {
            comandoBaseDatos = new OleDbCommand();
            comandoBaseDatos.Connection = coneccionBaseDatos;
            comandoBaseDatos.CommandType = System.Data.CommandType.Text;
            comandoBaseDatos.CommandText = "SELECT DISTINCT Producto FROM Ventas ";
            lectorDataReader = comandoBaseDatos.ExecuteReader();

            while (lectorDataReader.Read())
            {
                categoria.Items.Add(lectorDataReader[0]);
            }

        }
        public void CargarCategorias(ComboBox categoria)
        {
            comandoBaseDatos = new OleDbCommand();
            comandoBaseDatos.Connection = coneccionBaseDatos;
            comandoBaseDatos.CommandType =System.Data.CommandType.Text;
            comandoBaseDatos.CommandText = "SELECT DISTINCT Modelo FROM Productos ";
            lectorDataReader = comandoBaseDatos.ExecuteReader();

            while (lectorDataReader.Read())
            {
                categoria.Items.Add(lectorDataReader[0]);
            }

        }
       

        public void AgregarProducto(int id,string Nom,  DateTime fecha)
        {

                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;
                comandoBaseDatos.CommandType = CommandType.Text;
                // OleDb usa parámetros posicionales '?'
                comandoBaseDatos.CommandText =
                    "INSERT INTO Productos ([Id],[Nombre], [fechaRegistro]) VALUES (?,?,?)";

                comandoBaseDatos.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Integer, Value = id });
                comandoBaseDatos.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.VarChar, Value = Nom });
                
                comandoBaseDatos.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Date, Value = fecha });
                comandoBaseDatos.ExecuteNonQuery();
            
        }
        public int ObtenerProximoCodigo()
        {
            int proximoCodigo = 1;
            try
            {
                // Usamos la conexión ya abierta
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;
                comandoBaseDatos.CommandType = System.Data.CommandType.Text;
                comandoBaseDatos.CommandText = "SELECT MAX(id) FROM Productos";
                object resultado = comandoBaseDatos.ExecuteScalar();
                if (resultado != DBNull.Value)
                {
                    proximoCodigo = Convert.ToInt32(resultado) + 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el próximo código: " + ex.Message);
            }
            return proximoCodigo;
        }

        public int ObtenerProximoCodigoVentas()
        {
            int proximoCodigoVentas = 1;
            try
            {
                // Usamos la conexión ya abierta
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;
                comandoBaseDatos.CommandType = System.Data.CommandType.Text;
                comandoBaseDatos.CommandText = "SELECT MAX(Id) FROM Ventas";
                object resultados = comandoBaseDatos.ExecuteScalar();
                if (resultados != DBNull.Value)
                {
                    proximoCodigoVentas = Convert.ToInt32(resultados) + 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el próximo código ventas: " + ex.Message);
            }
            return proximoCodigoVentas;
        }

       
       
        public DataTable BuscarProductosPorNombre(string nombreBuscado)
        {
            using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
            {
                string query = "SELECT ID, Nombre,FechaRegistro " +
                               "FROM Productos " +
                               "WHERE Nombre LIKE @Nombre";

                using (OleDbCommand cmd = new OleDbCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Nombre", "%" + nombreBuscado + "%");

                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    DataTable tabla = new DataTable();

                    da.Fill(tabla);
                    return tabla;
                }
            }
        }



        public void AgregarProductoVentas(int id, DateTime fecha, string Pro, int Can )
        {

            
            comandoBaseDatos = new OleDbCommand();
            comandoBaseDatos.Connection = coneccionBaseDatos;
            comandoBaseDatos.CommandType = CommandType.Text;
            // OleDb usa parámetros posicionales '?'
            comandoBaseDatos.CommandText =
                "INSERT INTO Ventas ([id],[Fechaventa], [Producto], [Cantidad]) VALUES (?,?,?,?)";

            comandoBaseDatos.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Integer, Value = id });
            comandoBaseDatos.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Date, Value = fecha });
            comandoBaseDatos.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.VarChar, Value = Pro });
            comandoBaseDatos.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Integer, Value = Can });
            
            
            comandoBaseDatos.ExecuteNonQuery();

        }
    }

}

