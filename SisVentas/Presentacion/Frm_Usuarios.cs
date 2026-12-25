using SisVentas.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisVentas.Presentacion
{
    public partial class Frm_Usuarios : Form
    {
        public Frm_Usuarios()
        {
            InitializeComponent();
        }

        #region "Mis Variables"

        int nCodigo_us = 0;
        int nEstadoGuardar = 0;



        #endregion



        #region "Mis Métodos"

        private void Limpiar_texto()
        {
            txtLogin.Text = "";
            txtPassword.Text = "";
            textNombre_us.Text = "";
            comboBoxRolUsuario.Text = "";
        }

        private void Estado_texto(bool lEstado)
        {
            txtLogin.Enabled = lEstado;
            txtPassword.Enabled = lEstado;
            textNombre_us.Enabled = lEstado;
            comboBoxRolUsuario.Enabled = lEstado;
        }

        private void Estado_BotonesProcesos(bool lEstado)
        {
            
            btnCancelar.Visible = lEstado;
            btnGuardar.Visible = lEstado;
        }

        private void Estado_BotonesPrincipales(bool lEstado)
        {
            btn_NuevoUsuario.Enabled = lEstado;
            btn_ActulizarUsuario.Enabled = lEstado;
            btn_EstadoUsuario.Enabled = lEstado;
            btn_Retornar.Enabled = lEstado;
        }

        private void Formato()
        {
            //Formato de las columnas del DataGridView
            dataGridViewListado.Columns[0].Width = 100;
            dataGridViewListado.Columns[0].HeaderText = "Código-Usuario";
            dataGridViewListado.Columns[1].Width = 140;
            dataGridViewListado.Columns[1].HeaderText = "Login-Usuario";
            dataGridViewListado.Columns[2].Width = 180;
            dataGridViewListado.Columns[2].HeaderText = "Nombre-Usuario";
            dataGridViewListado.Columns[3].Width = 180;
            dataGridViewListado.Columns[3].HeaderText = "Rol-Usuario";
            dataGridViewListado.Columns[4].Width = 100;
            dataGridViewListado.Columns[4].HeaderText = "Activo";
            dataGridViewListado.Columns[5].Visible = false;

        }

        private void Listado_us(string cTexto)
        {
            // Método para listar los usuarios
            D_Usuarios Datos = new D_Usuarios();
            dataGridViewListado.DataSource = Datos.Listado_us(cTexto);
            this.Formato();
        }


        #endregion

        private void btn_Retornar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_NuevoUsuario_Click(object sender, EventArgs e)
        {
            nEstadoGuardar = 1; // Nuevo registro
            this.Limpiar_texto();
            this.Estado_texto(true);
            this.Estado_BotonesProcesos(true);
            this.Estado_BotonesPrincipales(false);
            this.txtLogin.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            nEstadoGuardar = 0; // Cancelar registro
            this.Limpiar_texto();
            this.Estado_texto(false);
            this.Estado_BotonesProcesos(false);
            this.Estado_BotonesPrincipales(true);
        }

        private void Frm_Usuarios_Load(object sender, EventArgs e)
        {
            this.Listado_us("%");
        }
    }
}
