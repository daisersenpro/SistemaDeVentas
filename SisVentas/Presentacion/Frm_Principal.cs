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
    public partial class Frm_Principal : Form
    {
        public Frm_Principal()
        {
            InitializeComponent();

            this.Text = string.Empty; // Eliminar el texto del formulario

            this.ControlBox = false;  // Eliminar los botones de minimizar, maximizar y cerrar

            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea; // Establecer los límites máximos del formulario
        }

        #region "Mis Variables"

        #region "Estilo para el control de Título"

        //Drag Form
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        #endregion

        internal int nCodigo_us { get; set; }
        internal string cLogin_us { get; set; }
        internal string cNombre_us { get; set; }
        internal string cDescripcion_ru { get; set; }
        internal int nCodigo_ru { get; set; }

        #endregion

        private void Frm_Principal_Load(object sender, EventArgs e)
        {
            lbl_nombre_us.Text = "USUARIO : " + cNombre_us;
            lblDescripcio_ru.Text = "ROL : " + cDescripcion_ru;
        }

        private void lbl_login_us_Click(object sender, EventArgs e)
        {

        }

        private void Pnl_titulo_MouseDown(object sender, MouseEventArgs e)
        {
            // Permite arrastrar el formulario al hacer clic en el panelTitulo
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void lbl_Titulo_FrmPrincipal_MouseDown(object sender, MouseEventArgs e)
        {
            // Permite arrastrar el formulario al hacer clic en el lbl_Titulo
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void pictureLogo_MouseDown(object sender, MouseEventArgs e)
        {
            // Permite arrastrar el formulario al hacer clic en el lbl_Titulo
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btn_CerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult Opcion = MessageBox.Show("¿Desea cerrar la sesión?", "Cerrar Sesión",
                                                    MessageBoxButtons.OKCancel,
                                                    MessageBoxIcon.Question);
            if(Opcion == DialogResult.OK)
            {
                // Código para cerrar la sesión
                this.Close(); // Cierra el formulario principal
            }
        }

        private void btn_Usuarios_Click(object sender, EventArgs e)
        {
            Frm_Usuarios oFrm_us = new Frm_Usuarios();
            oFrm_us.ShowDialog();
        }
    }
}
