
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SisVentas.Datos;

namespace SisVentas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                using (MySqlConnection SqlCon = Conexion.getInstancia().CrearConexion())
                {
                    //SqlCon.Open();
                    //MessageBox.Show("Conexión exitosa a MySQL");
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error de conexión: " + ex.Message);
                //return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Presentacion.Frm_Principal());
        }
    }
}
