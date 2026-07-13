namespace Proyecto_IS___Regal_y_Ferreiro
{
    partial class frmLogin
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.TxtBox_Nombre_LogIn = new System.Windows.Forms.TextBox();
            this.TxtBox_Contraseña_LogIn = new System.Windows.Forms.TextBox();
            this.Btn_IniciarSesion_LogIn = new System.Windows.Forms.Button();
            this.Lbl_Nombre_LogIn = new System.Windows.Forms.Label();
            this.Lbl_Contraseña_LogIn = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // TxtBox_Nombre_LogIn
            // 
            this.TxtBox_Nombre_LogIn.Location = new System.Drawing.Point(91, 10);
            this.TxtBox_Nombre_LogIn.Margin = new System.Windows.Forms.Padding(2);
            this.TxtBox_Nombre_LogIn.MaximumSize = new System.Drawing.Size(182, 22);
            this.TxtBox_Nombre_LogIn.MinimumSize = new System.Drawing.Size(182, 22);
            this.TxtBox_Nombre_LogIn.Name = "TxtBox_Nombre_LogIn";
            this.TxtBox_Nombre_LogIn.Size = new System.Drawing.Size(182, 20);
            this.TxtBox_Nombre_LogIn.TabIndex = 0;
            // 
            // TxtBox_Contraseña_LogIn
            // 
            this.TxtBox_Contraseña_LogIn.Location = new System.Drawing.Point(91, 39);
            this.TxtBox_Contraseña_LogIn.Margin = new System.Windows.Forms.Padding(2);
            this.TxtBox_Contraseña_LogIn.MaximumSize = new System.Drawing.Size(182, 22);
            this.TxtBox_Contraseña_LogIn.MinimumSize = new System.Drawing.Size(182, 22);
            this.TxtBox_Contraseña_LogIn.Name = "TxtBox_Contraseña_LogIn";
            this.TxtBox_Contraseña_LogIn.Size = new System.Drawing.Size(182, 20);
            this.TxtBox_Contraseña_LogIn.TabIndex = 1;
            this.TxtBox_Contraseña_LogIn.UseSystemPasswordChar = true;
            // 
            // Btn_IniciarSesion_LogIn
            // 
            this.Btn_IniciarSesion_LogIn.Location = new System.Drawing.Point(12, 66);
            this.Btn_IniciarSesion_LogIn.Margin = new System.Windows.Forms.Padding(2);
            this.Btn_IniciarSesion_LogIn.Name = "Btn_IniciarSesion_LogIn";
            this.Btn_IniciarSesion_LogIn.Size = new System.Drawing.Size(260, 26);
            this.Btn_IniciarSesion_LogIn.TabIndex = 2;
            this.Btn_IniciarSesion_LogIn.Text = "Iniciar Sesion";
            this.Btn_IniciarSesion_LogIn.UseVisualStyleBackColor = true;
            this.Btn_IniciarSesion_LogIn.Click += new System.EventHandler(this.Btn_IniciarSesion_LogIn_Click);
            // 
            // Lbl_Nombre_LogIn
            // 
            this.Lbl_Nombre_LogIn.AutoSize = true;
            this.Lbl_Nombre_LogIn.Location = new System.Drawing.Point(10, 11);
            this.Lbl_Nombre_LogIn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Nombre_LogIn.Name = "Lbl_Nombre_LogIn";
            this.Lbl_Nombre_LogIn.Size = new System.Drawing.Size(44, 13);
            this.Lbl_Nombre_LogIn.TabIndex = 3;
            this.Lbl_Nombre_LogIn.Text = "Nombre";
            // 
            // Lbl_Contraseña_LogIn
            // 
            this.Lbl_Contraseña_LogIn.AutoSize = true;
            this.Lbl_Contraseña_LogIn.Location = new System.Drawing.Point(10, 43);
            this.Lbl_Contraseña_LogIn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Contraseña_LogIn.Name = "Lbl_Contraseña_LogIn";
            this.Lbl_Contraseña_LogIn.Size = new System.Drawing.Size(61, 13);
            this.Lbl_Contraseña_LogIn.TabIndex = 4;
            this.Lbl_Contraseña_LogIn.Text = "Contraseña";
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(286, 102);
            this.Controls.Add(this.Lbl_Contraseña_LogIn);
            this.Controls.Add(this.Lbl_Nombre_LogIn);
            this.Controls.Add(this.Btn_IniciarSesion_LogIn);
            this.Controls.Add(this.TxtBox_Contraseña_LogIn);
            this.Controls.Add(this.TxtBox_Nombre_LogIn);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(302, 141);
            this.MinimumSize = new System.Drawing.Size(302, 141);
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inicio de Sesion";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmLogin_FormClosing);
            this.Load += new System.EventHandler(this.frmLogin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TxtBox_Nombre_LogIn;
        private System.Windows.Forms.TextBox TxtBox_Contraseña_LogIn;
        private System.Windows.Forms.Button Btn_IniciarSesion_LogIn;
        private System.Windows.Forms.Label Lbl_Nombre_LogIn;
        private System.Windows.Forms.Label Lbl_Contraseña_LogIn;
    }
}

