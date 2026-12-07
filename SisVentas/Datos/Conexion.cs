
using System;
using MySql.Data.MySqlClient;

namespace SisVentas.Datos
{
    public class Conexion
    {
        private string Basededatos;
        private string Servidor;
        private string Puerto;
        private string Usuario;
        private string Clave;

        private static Conexion Con = null;

        // Constructor privado
        private Conexion()
        {
            this.Basededatos = "bd_ventas";
            this.Servidor = "localhost";
            this.Puerto = "3306";
            this.Usuario = "root";
            this.Clave = "1234";
        }

        // Crear conexión
        public MySqlConnection CrearConexion()
        {
            MySqlConnection Cadena = new MySqlConnection();

            try
            {
                Cadena.ConnectionString =
                    "Server=" + this.Servidor +
                    ";Port=" + this.Puerto +
                    ";Database=" + this.Basededatos +
                    ";Uid=" + this.Usuario +
                    ";Pwd=" + this.Clave + ";";
            }
            catch (Exception)
            {
                Cadena.Dispose();
                throw;
            }

            return Cadena;
        }

        // Obtener instancia Singleton
        public static Conexion getInstancia()
        {
            if (Con == null)
            {
                Con = new Conexion();
            }

            return Con;
        }
    }
}
