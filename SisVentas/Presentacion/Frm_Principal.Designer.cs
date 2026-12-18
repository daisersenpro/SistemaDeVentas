namespace SisVentas.Presentacion
{
    partial class Frm_Principal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Principal));
            this.Pnl_opciones = new System.Windows.Forms.Panel();
            this.btn_CerrarSesion = new System.Windows.Forms.Button();
            this.btn_Usuarios = new System.Windows.Forms.Button();
            this.btn_Empresa = new System.Windows.Forms.Button();
            this.Pnl_titulo = new System.Windows.Forms.Panel();
            this.pictureLogo = new System.Windows.Forms.PictureBox();
            this.lbl_Titulo_FrmPrincipal = new System.Windows.Forms.Label();
            this.Pnl_barraestado = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblDescripcio_ru = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_nombre_us = new System.Windows.Forms.Label();
            this.Pnl_contenido = new System.Windows.Forms.Panel();
            this.btn_Reportes = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btn_Ventas = new System.Windows.Forms.Button();
            this.btn_Compras = new System.Windows.Forms.Button();
            this.btn_Clientes = new System.Windows.Forms.Button();
            this.btn_Proveedores = new System.Windows.Forms.Button();
            this.btn_Familias = new System.Windows.Forms.Button();
            this.btn_Productos = new System.Windows.Forms.Button();
            this.Pnl_opciones.SuspendLayout();
            this.Pnl_titulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).BeginInit();
            this.Pnl_barraestado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.Pnl_contenido.SuspendLayout();
            this.SuspendLayout();
            // 
            // Pnl_opciones
            // 
            this.Pnl_opciones.BackColor = System.Drawing.Color.Gainsboro;
            this.Pnl_opciones.Controls.Add(this.btn_CerrarSesion);
            this.Pnl_opciones.Controls.Add(this.btn_Usuarios);
            this.Pnl_opciones.Controls.Add(this.btn_Empresa);
            this.Pnl_opciones.Dock = System.Windows.Forms.DockStyle.Right;
            this.Pnl_opciones.Location = new System.Drawing.Point(1016, 0);
            this.Pnl_opciones.Name = "Pnl_opciones";
            this.Pnl_opciones.Size = new System.Drawing.Size(200, 665);
            this.Pnl_opciones.TabIndex = 0;
            // 
            // btn_CerrarSesion
            // 
            this.btn_CerrarSesion.Font = new System.Drawing.Font("Gill Sans MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CerrarSesion.Location = new System.Drawing.Point(6, 607);
            this.btn_CerrarSesion.Name = "btn_CerrarSesion";
            this.btn_CerrarSesion.Size = new System.Drawing.Size(182, 48);
            this.btn_CerrarSesion.TabIndex = 2;
            this.btn_CerrarSesion.Text = "Cerrar Sesión";
            this.btn_CerrarSesion.UseVisualStyleBackColor = true;
            this.btn_CerrarSesion.Click += new System.EventHandler(this.btn_CerrarSesion_Click);
            // 
            // btn_Usuarios
            // 
            this.btn_Usuarios.Font = new System.Drawing.Font("Gill Sans MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Usuarios.Location = new System.Drawing.Point(6, 67);
            this.btn_Usuarios.Name = "btn_Usuarios";
            this.btn_Usuarios.Size = new System.Drawing.Size(182, 48);
            this.btn_Usuarios.TabIndex = 1;
            this.btn_Usuarios.Text = "Usuarios";
            this.btn_Usuarios.UseVisualStyleBackColor = true;
            this.btn_Usuarios.Click += new System.EventHandler(this.btn_Usuarios_Click);
            // 
            // btn_Empresa
            // 
            this.btn_Empresa.Font = new System.Drawing.Font("Gill Sans MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Empresa.Location = new System.Drawing.Point(6, 13);
            this.btn_Empresa.Name = "btn_Empresa";
            this.btn_Empresa.Size = new System.Drawing.Size(182, 48);
            this.btn_Empresa.TabIndex = 0;
            this.btn_Empresa.Text = "Empresa";
            this.btn_Empresa.UseVisualStyleBackColor = true;
            // 
            // Pnl_titulo
            // 
            this.Pnl_titulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.Pnl_titulo.Controls.Add(this.pictureLogo);
            this.Pnl_titulo.Controls.Add(this.lbl_Titulo_FrmPrincipal);
            this.Pnl_titulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.Pnl_titulo.Location = new System.Drawing.Point(0, 0);
            this.Pnl_titulo.Name = "Pnl_titulo";
            this.Pnl_titulo.Size = new System.Drawing.Size(1016, 79);
            this.Pnl_titulo.TabIndex = 1;
            this.Pnl_titulo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Pnl_titulo_MouseDown);
            // 
            // pictureLogo
            // 
            this.pictureLogo.Image = global::SisVentas.Properties.Resources.logo_siste_venta;
            this.pictureLogo.Location = new System.Drawing.Point(46, -10);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.Size = new System.Drawing.Size(98, 95);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureLogo.TabIndex = 2;
            this.pictureLogo.TabStop = false;
            this.pictureLogo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureLogo_MouseDown);
            // 
            // lbl_Titulo_FrmPrincipal
            // 
            this.lbl_Titulo_FrmPrincipal.AutoSize = true;
            this.lbl_Titulo_FrmPrincipal.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Titulo_FrmPrincipal.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbl_Titulo_FrmPrincipal.Location = new System.Drawing.Point(141, 25);
            this.lbl_Titulo_FrmPrincipal.Name = "lbl_Titulo_FrmPrincipal";
            this.lbl_Titulo_FrmPrincipal.Size = new System.Drawing.Size(252, 30);
            this.lbl_Titulo_FrmPrincipal.TabIndex = 1;
            this.lbl_Titulo_FrmPrincipal.Text = "Sistema de Ventas";
            this.lbl_Titulo_FrmPrincipal.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lbl_Titulo_FrmPrincipal_MouseDown);
            // 
            // Pnl_barraestado
            // 
            this.Pnl_barraestado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Pnl_barraestado.Controls.Add(this.pictureBox2);
            this.Pnl_barraestado.Controls.Add(this.lblDescripcio_ru);
            this.Pnl_barraestado.Controls.Add(this.pictureBox1);
            this.Pnl_barraestado.Controls.Add(this.lbl_nombre_us);
            this.Pnl_barraestado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Pnl_barraestado.Location = new System.Drawing.Point(0, 579);
            this.Pnl_barraestado.Name = "Pnl_barraestado";
            this.Pnl_barraestado.Size = new System.Drawing.Size(1016, 86);
            this.Pnl_barraestado.TabIndex = 2;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::SisVentas.Properties.Resources.Usuario1;
            this.pictureBox2.Location = new System.Drawing.Point(12, 44);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(36, 32);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // lblDescripcio_ru
            // 
            this.lblDescripcio_ru.AutoSize = true;
            this.lblDescripcio_ru.Font = new System.Drawing.Font("Gill Sans MT", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcio_ru.Location = new System.Drawing.Point(52, 50);
            this.lblDescripcio_ru.Name = "lblDescripcio_ru";
            this.lblDescripcio_ru.Size = new System.Drawing.Size(37, 21);
            this.lblDescripcio_ru.TabIndex = 2;
            this.lblDescripcio_ru.Text = "Rol :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SisVentas.Properties.Resources.Usuario1;
            this.pictureBox1.Location = new System.Drawing.Point(12, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(36, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // lbl_nombre_us
            // 
            this.lbl_nombre_us.AutoSize = true;
            this.lbl_nombre_us.Font = new System.Drawing.Font("Gill Sans MT", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nombre_us.Location = new System.Drawing.Point(51, 16);
            this.lbl_nombre_us.Name = "lbl_nombre_us";
            this.lbl_nombre_us.Size = new System.Drawing.Size(49, 21);
            this.lbl_nombre_us.TabIndex = 0;
            this.lbl_nombre_us.Text = "Login :";
            this.lbl_nombre_us.Click += new System.EventHandler(this.lbl_login_us_Click);
            // 
            // Pnl_contenido
            // 
            this.Pnl_contenido.BackColor = System.Drawing.Color.White;
            this.Pnl_contenido.Controls.Add(this.btn_Reportes);
            this.Pnl_contenido.Controls.Add(this.btn_Ventas);
            this.Pnl_contenido.Controls.Add(this.btn_Compras);
            this.Pnl_contenido.Controls.Add(this.btn_Clientes);
            this.Pnl_contenido.Controls.Add(this.btn_Proveedores);
            this.Pnl_contenido.Controls.Add(this.btn_Familias);
            this.Pnl_contenido.Controls.Add(this.btn_Productos);
            this.Pnl_contenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Pnl_contenido.Location = new System.Drawing.Point(0, 79);
            this.Pnl_contenido.Name = "Pnl_contenido";
            this.Pnl_contenido.Size = new System.Drawing.Size(1016, 500);
            this.Pnl_contenido.TabIndex = 3;
            // 
            // btn_Reportes
            // 
            this.btn_Reportes.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Reportes.ImageKey = "reporte.png";
            this.btn_Reportes.ImageList = this.imageList1;
            this.btn_Reportes.Location = new System.Drawing.Point(511, 238);
            this.btn_Reportes.Name = "btn_Reportes";
            this.btn_Reportes.Size = new System.Drawing.Size(110, 100);
            this.btn_Reportes.TabIndex = 7;
            this.btn_Reportes.Text = "Reportes";
            this.btn_Reportes.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Reportes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_Reportes.UseVisualStyleBackColor = true;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "empresa1.png");
            this.imageList1.Images.SetKeyName(1, "producto.png");
            this.imageList1.Images.SetKeyName(2, "carpetas.png");
            this.imageList1.Images.SetKeyName(3, "proveedor.png");
            this.imageList1.Images.SetKeyName(4, "carretilla.png");
            this.imageList1.Images.SetKeyName(5, "punto-de-venta.png");
            this.imageList1.Images.SetKeyName(6, "cliente.png");
            this.imageList1.Images.SetKeyName(7, "reporte.png");
            // 
            // btn_Ventas
            // 
            this.btn_Ventas.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Ventas.ImageKey = "punto-de-venta.png";
            this.btn_Ventas.ImageList = this.imageList1;
            this.btn_Ventas.Location = new System.Drawing.Point(155, 238);
            this.btn_Ventas.Name = "btn_Ventas";
            this.btn_Ventas.Size = new System.Drawing.Size(110, 100);
            this.btn_Ventas.TabIndex = 6;
            this.btn_Ventas.Text = "Ventas";
            this.btn_Ventas.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Ventas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_Ventas.UseVisualStyleBackColor = true;
            // 
            // btn_Compras
            // 
            this.btn_Compras.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Compras.ImageKey = "carretilla.png";
            this.btn_Compras.ImageList = this.imageList1;
            this.btn_Compras.Location = new System.Drawing.Point(334, 238);
            this.btn_Compras.Name = "btn_Compras";
            this.btn_Compras.Size = new System.Drawing.Size(110, 100);
            this.btn_Compras.TabIndex = 5;
            this.btn_Compras.Text = "Compras";
            this.btn_Compras.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Compras.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_Compras.UseVisualStyleBackColor = true;
            // 
            // btn_Clientes
            // 
            this.btn_Clientes.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Clientes.ImageKey = "cliente.png";
            this.btn_Clientes.ImageList = this.imageList1;
            this.btn_Clientes.Location = new System.Drawing.Point(511, 54);
            this.btn_Clientes.Name = "btn_Clientes";
            this.btn_Clientes.Size = new System.Drawing.Size(110, 100);
            this.btn_Clientes.TabIndex = 4;
            this.btn_Clientes.Text = "Clientes";
            this.btn_Clientes.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Clientes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_Clientes.UseVisualStyleBackColor = true;
            // 
            // btn_Proveedores
            // 
            this.btn_Proveedores.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Proveedores.ImageKey = "proveedor.png";
            this.btn_Proveedores.ImageList = this.imageList1;
            this.btn_Proveedores.Location = new System.Drawing.Point(680, 54);
            this.btn_Proveedores.Name = "btn_Proveedores";
            this.btn_Proveedores.Size = new System.Drawing.Size(110, 100);
            this.btn_Proveedores.TabIndex = 3;
            this.btn_Proveedores.Text = "Proveedores";
            this.btn_Proveedores.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Proveedores.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_Proveedores.UseVisualStyleBackColor = true;
            // 
            // btn_Familias
            // 
            this.btn_Familias.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Familias.ImageKey = "carpetas.png";
            this.btn_Familias.ImageList = this.imageList1;
            this.btn_Familias.Location = new System.Drawing.Point(334, 54);
            this.btn_Familias.Name = "btn_Familias";
            this.btn_Familias.Size = new System.Drawing.Size(110, 100);
            this.btn_Familias.TabIndex = 2;
            this.btn_Familias.Text = "Familias Productos";
            this.btn_Familias.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Familias.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_Familias.UseVisualStyleBackColor = true;
            // 
            // btn_Productos
            // 
            this.btn_Productos.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Productos.ImageKey = "producto.png";
            this.btn_Productos.ImageList = this.imageList1;
            this.btn_Productos.Location = new System.Drawing.Point(155, 54);
            this.btn_Productos.Name = "btn_Productos";
            this.btn_Productos.Size = new System.Drawing.Size(110, 100);
            this.btn_Productos.TabIndex = 1;
            this.btn_Productos.Text = "Productos";
            this.btn_Productos.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Productos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_Productos.UseVisualStyleBackColor = true;
            // 
            // Frm_Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1216, 665);
            this.Controls.Add(this.Pnl_contenido);
            this.Controls.Add(this.Pnl_barraestado);
            this.Controls.Add(this.Pnl_titulo);
            this.Controls.Add(this.Pnl_opciones);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_Principal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Ventas 1.0.0";
            this.Load += new System.EventHandler(this.Frm_Principal_Load);
            this.Pnl_opciones.ResumeLayout(false);
            this.Pnl_titulo.ResumeLayout(false);
            this.Pnl_titulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).EndInit();
            this.Pnl_barraestado.ResumeLayout(false);
            this.Pnl_barraestado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.Pnl_contenido.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Pnl_opciones;
        private System.Windows.Forms.Panel Pnl_titulo;
        private System.Windows.Forms.Panel Pnl_barraestado;
        private System.Windows.Forms.Panel Pnl_contenido;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btn_Reportes;
        private System.Windows.Forms.Button btn_Ventas;
        private System.Windows.Forms.Button btn_Compras;
        private System.Windows.Forms.Button btn_Clientes;
        private System.Windows.Forms.Button btn_Proveedores;
        private System.Windows.Forms.Button btn_Familias;
        private System.Windows.Forms.Button btn_Productos;
        private System.Windows.Forms.Label lbl_nombre_us;
        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.Label lbl_Titulo_FrmPrincipal;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblDescripcio_ru;
        private System.Windows.Forms.Button btn_Empresa;
        private System.Windows.Forms.Button btn_Usuarios;
        private System.Windows.Forms.Button btn_CerrarSesion;
    }
}