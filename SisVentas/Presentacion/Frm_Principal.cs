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
    public partial class Frm_Principal : Form
    {
        public Frm_Principal()
        {
            InitializeComponent();
        }

        #region "Mis Variables"

        internal int nCodigo_us { get; set; }
        internal string cLogin_us { get; set; }
        internal string cNombre_us { get; set; }
        internal string cDescripcion_ru { get; set; }
        internal int nCodigo_ru { get; set; }

        #endregion
    }
}
