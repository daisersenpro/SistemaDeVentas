namespace SisVentas.Presentacion
{
    partial class Frm_Usuarios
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
            this.panelTareas = new System.Windows.Forms.Panel();
            this.btn_Retornar = new System.Windows.Forms.Button();
            this.btn_Estado = new System.Windows.Forms.Button();
            this.btn_ActulizarUsuario = new System.Windows.Forms.Button();
            this.btn_NuevoUsuario = new System.Windows.Forms.Button();
            this.panelTitulo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelTrabajo = new System.Windows.Forms.Panel();
            this.panelTareas.SuspendLayout();
            this.panelTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTareas
            // 
            this.panelTareas.BackColor = System.Drawing.Color.Gainsboro;
            this.panelTareas.Controls.Add(this.btn_Retornar);
            this.panelTareas.Controls.Add(this.btn_Estado);
            this.panelTareas.Controls.Add(this.btn_ActulizarUsuario);
            this.panelTareas.Controls.Add(this.btn_NuevoUsuario);
            this.panelTareas.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelTareas.Location = new System.Drawing.Point(557, 0);
            this.panelTareas.Name = "panelTareas";
            this.panelTareas.Size = new System.Drawing.Size(194, 519);
            this.panelTareas.TabIndex = 0;
            // 
            // btn_Retornar
            // 
            this.btn_Retornar.BackColor = System.Drawing.Color.MediumBlue;
            this.btn_Retornar.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_Retornar.Font = new System.Drawing.Font("Gill Sans MT", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Retornar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Retornar.Location = new System.Drawing.Point(6, 462);
            this.btn_Retornar.Name = "btn_Retornar";
            this.btn_Retornar.Size = new System.Drawing.Size(182, 45);
            this.btn_Retornar.TabIndex = 3;
            this.btn_Retornar.Text = "Retornar";
            this.btn_Retornar.UseVisualStyleBackColor = false;
            this.btn_Retornar.Click += new System.EventHandler(this.btn_Retornar_Click);
            // 
            // btn_Estado
            // 
            this.btn_Estado.FlatAppearance.BorderColor = System.Drawing.Color.Blue;
            this.btn_Estado.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_Estado.Font = new System.Drawing.Font("Gill Sans MT", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Estado.Location = new System.Drawing.Point(6, 175);
            this.btn_Estado.Name = "btn_Estado";
            this.btn_Estado.Size = new System.Drawing.Size(182, 45);
            this.btn_Estado.TabIndex = 2;
            this.btn_Estado.Text = "Estado de Usuario";
            this.btn_Estado.UseVisualStyleBackColor = true;
            // 
            // btn_ActulizarUsuario
            // 
            this.btn_ActulizarUsuario.FlatAppearance.BorderColor = System.Drawing.Color.Blue;
            this.btn_ActulizarUsuario.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_ActulizarUsuario.Font = new System.Drawing.Font("Gill Sans MT", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ActulizarUsuario.Location = new System.Drawing.Point(6, 124);
            this.btn_ActulizarUsuario.Name = "btn_ActulizarUsuario";
            this.btn_ActulizarUsuario.Size = new System.Drawing.Size(182, 45);
            this.btn_ActulizarUsuario.TabIndex = 1;
            this.btn_ActulizarUsuario.Text = "Actualizar Usuario";
            this.btn_ActulizarUsuario.UseVisualStyleBackColor = true;
            // 
            // btn_NuevoUsuario
            // 
            this.btn_NuevoUsuario.FlatAppearance.BorderColor = System.Drawing.Color.Blue;
            this.btn_NuevoUsuario.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_NuevoUsuario.Font = new System.Drawing.Font("Gill Sans MT", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_NuevoUsuario.Location = new System.Drawing.Point(6, 73);
            this.btn_NuevoUsuario.Name = "btn_NuevoUsuario";
            this.btn_NuevoUsuario.Size = new System.Drawing.Size(182, 45);
            this.btn_NuevoUsuario.TabIndex = 0;
            this.btn_NuevoUsuario.Text = "Nuevo Usuario";
            this.btn_NuevoUsuario.UseVisualStyleBackColor = true;
            // 
            // panelTitulo
            // 
            this.panelTitulo.BackColor = System.Drawing.Color.MidnightBlue;
            this.panelTitulo.Controls.Add(this.pictureBox1);
            this.panelTitulo.Controls.Add(this.label1);
            this.panelTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitulo.ForeColor = System.Drawing.Color.MediumBlue;
            this.panelTitulo.Location = new System.Drawing.Point(0, 0);
            this.panelTitulo.Name = "panelTitulo";
            this.panelTitulo.Size = new System.Drawing.Size(557, 55);
            this.panelTitulo.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SisVentas.Properties.Resources.Usuario_1;
            this.pictureBox1.Location = new System.Drawing.Point(12, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 46);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Gill Sans MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(62, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Usuarios";
            // 
            // panelTrabajo
            // 
            this.panelTrabajo.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panelTrabajo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTrabajo.Location = new System.Drawing.Point(0, 55);
            this.panelTrabajo.Name = "panelTrabajo";
            this.panelTrabajo.Size = new System.Drawing.Size(557, 464);
            this.panelTrabajo.TabIndex = 2;
            // 
            // Frm_Usuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(751, 519);
            this.Controls.Add(this.panelTrabajo);
            this.Controls.Add(this.panelTitulo);
            this.Controls.Add(this.panelTareas);
            this.Name = "Frm_Usuarios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_Usuarios";
            this.panelTareas.ResumeLayout(false);
            this.panelTitulo.ResumeLayout(false);
            this.panelTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTareas;
        private System.Windows.Forms.Panel panelTitulo;
        private System.Windows.Forms.Panel panelTrabajo;
        private System.Windows.Forms.Button btn_NuevoUsuario;
        private System.Windows.Forms.Button btn_ActulizarUsuario;
        private System.Windows.Forms.Button btn_Retornar;
        private System.Windows.Forms.Button btn_Estado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}