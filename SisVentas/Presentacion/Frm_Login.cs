using SisVentas.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisVentas.Presentacion
{
    public partial class Frm_Login : Form
    {
        public Frm_Login()
        {
            InitializeComponent();
            this.toolTip1.SetToolTip(this.btn_Iniciar, "Ingresar al sistema"); // Agregar un tooltip al botón btn_Iniciar

            this.toolTip1.SetToolTip(this.btn_Salir, "Salir del sistema"); // Agregar un tooltip al botón btn_Salir

            this.Text = string.Empty; // Eliminar el texto del formulario
            
            this.ControlBox = false;  // Eliminar los botones de minimizar, maximizar y cerrar
            
            this.MaximizedBounds=Screen.FromHandle(this.Handle).WorkingArea; // Establecer los límites máximos del formulario
        }

        #region "Estilo para el control de Título"

        //Drag Form
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        #endregion


        #region "Mis Métodos"

            private void Logout(object sender, EventArgs e)
            {
                // Código para cerrar sesión
            this.txtlogin.Text = ""; // Limpiar los campos de inicio de sesión
            this.txtPassword.Text = ""; // Limpiar los campos de inicio de sesión
            this.Show(); // Muestra el formulario de inicio de sesión nuevamente
            this.txtlogin.Select();// Establece el foco en el campo de inicio de sesión
        }
        
        #endregion


        private void panelTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            // Permite arrastrar el formulario al hacer clic en el panelTitulo
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_Titulo_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panelImagen_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Frm_Login_Load(object sender, EventArgs e)
        {

        }

        private void lbl_Titulo_MouseDown(object sender, MouseEventArgs e)
        {
            // Permite arrastrar el formulario al hacer clic en el lbl_Titulo
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Cierra la aplicación al hacer clic en el botón btn_Salir
        }

        private void btn_Iniciar_Click(object sender, EventArgs e)
        {
            DataTable TablaLogin = new DataTable();
            D_Usuarios Datos = new D_Usuarios();
            TablaLogin = Datos.Login_us(txtlogin.Text, txtPassword.Text);
            if (TablaLogin.Rows.Count > 0)
            {
                // El inicio de sesión es válido, envia al formulario principal
                Frm_Principal oFrm_Principal = new Frm_Principal();
                oFrm_Principal.nCodigo_us=Convert.ToInt32(TablaLogin.Rows[0][0]);// Asignar el valor de nCodigo_us desde la tabla de inicio de sesión
                oFrm_Principal.cLogin_us = Convert.ToString(TablaLogin.Rows[0][1]);// Asignar el valor de cLogin_us desde la tabla de inicio de sesión
                oFrm_Principal.cNombre_us = Convert.ToString(TablaLogin.Rows[0][2]);// Asignar el valor de cNombre_us desde la tabla de inicio de sesión
                oFrm_Principal.cDescripcion_ru = Convert.ToString(TablaLogin.Rows[0][3]);// Asignar el valor de cDescripcion_ru desde la tabla de inicio de sesión
                oFrm_Principal.nCodigo_ru = Convert.ToInt32(TablaLogin.Rows[0][4]);
                oFrm_Principal.Show();
                oFrm_Principal.FormClosed += Logout; // Suscribirse al evento FormClosed del formulario principal para cerrar sesión
                this.Hide(); // Oculta el formulario de inicio de sesión

            }
            else
            {
                // El inicio de sesión no es válido
                MessageBox.Show("Usuario o contraseña incorrectos",
                                "Sistema de Ventas",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation);
            }
        }
    }
}
