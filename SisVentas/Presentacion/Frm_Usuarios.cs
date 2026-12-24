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
            
            btnCancelar.Enabled = lEstado;
            btnGuardar.Enabled = lEstado;
        }

        private void Estado_BotonesPrincipales(bool lEstado)
        {
            btn_NuevoUsuario.Enabled = lEstado;
            btn_ActulizarUsuario.Enabled = lEstado;
            btn_EstadoUsuario.Enabled = lEstado;
            btn_Retornar.Enabled = lEstado;
        }
        #endregion

        private void btn_Retornar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
