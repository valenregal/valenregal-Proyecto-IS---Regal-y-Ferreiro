namespace Proyecto_IS___Regal_y_Ferreiro
{
    partial class frmPermisosUsuarios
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
            this.Btn_Refrescar_PermisosUsuarios = new System.Windows.Forms.Button();
            this.Btn_Quitar_PermisosUsuarios = new System.Windows.Forms.Button();
            this.Btn_Asignar_PermisosUsuarios = new System.Windows.Forms.Button();
            this.ListBox_Disponibles_PermisosUsuarios = new System.Windows.Forms.ListBox();
            this.Lbl_Usuarios_PermisosUsuarios = new System.Windows.Forms.Label();
            this.TreeView_Asignados_PermisosUsuarios = new System.Windows.Forms.TreeView();
            this.ComboBox_Usuario_PermisosUsuarios = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // Btn_Refrescar_PermisosUsuarios
            // 
            this.Btn_Refrescar_PermisosUsuarios.Location = new System.Drawing.Point(460, 403);
            this.Btn_Refrescar_PermisosUsuarios.Name = "Btn_Refrescar_PermisosUsuarios";
            this.Btn_Refrescar_PermisosUsuarios.Size = new System.Drawing.Size(283, 44);
            this.Btn_Refrescar_PermisosUsuarios.TabIndex = 13;
            this.Btn_Refrescar_PermisosUsuarios.Text = "Refrescar";
            this.Btn_Refrescar_PermisosUsuarios.UseVisualStyleBackColor = true;
            this.Btn_Refrescar_PermisosUsuarios.Click += new System.EventHandler(this.Btn_Refrescar_PermisosUsuarios_Click);
            // 
            // Btn_Quitar_PermisosUsuarios
            // 
            this.Btn_Quitar_PermisosUsuarios.Location = new System.Drawing.Point(508, 139);
            this.Btn_Quitar_PermisosUsuarios.Name = "Btn_Quitar_PermisosUsuarios";
            this.Btn_Quitar_PermisosUsuarios.Size = new System.Drawing.Size(176, 34);
            this.Btn_Quitar_PermisosUsuarios.TabIndex = 12;
            this.Btn_Quitar_PermisosUsuarios.Text = "Quitar";
            this.Btn_Quitar_PermisosUsuarios.UseVisualStyleBackColor = true;
            this.Btn_Quitar_PermisosUsuarios.Click += new System.EventHandler(this.Btn_Quitar_PermisosUsuarios_Click);
            // 
            // Btn_Asignar_PermisosUsuarios
            // 
            this.Btn_Asignar_PermisosUsuarios.Location = new System.Drawing.Point(508, 69);
            this.Btn_Asignar_PermisosUsuarios.Name = "Btn_Asignar_PermisosUsuarios";
            this.Btn_Asignar_PermisosUsuarios.Size = new System.Drawing.Size(176, 36);
            this.Btn_Asignar_PermisosUsuarios.TabIndex = 11;
            this.Btn_Asignar_PermisosUsuarios.Text = "Asisgnar";
            this.Btn_Asignar_PermisosUsuarios.UseVisualStyleBackColor = true;
            this.Btn_Asignar_PermisosUsuarios.Click += new System.EventHandler(this.Btn_Asignar_PermisosUsuarios_Click);
            // 
            // ListBox_Disponibles_PermisosUsuarios
            // 
            this.ListBox_Disponibles_PermisosUsuarios.FormattingEnabled = true;
            this.ListBox_Disponibles_PermisosUsuarios.Location = new System.Drawing.Point(247, 14);
            this.ListBox_Disponibles_PermisosUsuarios.Name = "ListBox_Disponibles_PermisosUsuarios";
            this.ListBox_Disponibles_PermisosUsuarios.Size = new System.Drawing.Size(207, 433);
            this.ListBox_Disponibles_PermisosUsuarios.TabIndex = 10;
            // 
            // Lbl_Usuarios_PermisosUsuarios
            // 
            this.Lbl_Usuarios_PermisosUsuarios.AutoSize = true;
            this.Lbl_Usuarios_PermisosUsuarios.Location = new System.Drawing.Point(461, 18);
            this.Lbl_Usuarios_PermisosUsuarios.Name = "Lbl_Usuarios_PermisosUsuarios";
            this.Lbl_Usuarios_PermisosUsuarios.Size = new System.Drawing.Size(43, 13);
            this.Lbl_Usuarios_PermisosUsuarios.TabIndex = 9;
            this.Lbl_Usuarios_PermisosUsuarios.Text = "Usuario";
            // 
            // TreeView_Asignados_PermisosUsuarios
            // 
            this.TreeView_Asignados_PermisosUsuarios.Location = new System.Drawing.Point(11, 14);
            this.TreeView_Asignados_PermisosUsuarios.Name = "TreeView_Asignados_PermisosUsuarios";
            this.TreeView_Asignados_PermisosUsuarios.Size = new System.Drawing.Size(230, 433);
            this.TreeView_Asignados_PermisosUsuarios.TabIndex = 8;
            // 
            // ComboBox_Usuario_PermisosUsuarios
            // 
            this.ComboBox_Usuario_PermisosUsuarios.FormattingEnabled = true;
            this.ComboBox_Usuario_PermisosUsuarios.Location = new System.Drawing.Point(510, 15);
            this.ComboBox_Usuario_PermisosUsuarios.Name = "ComboBox_Usuario_PermisosUsuarios";
            this.ComboBox_Usuario_PermisosUsuarios.Size = new System.Drawing.Size(174, 21);
            this.ComboBox_Usuario_PermisosUsuarios.TabIndex = 7;
            this.ComboBox_Usuario_PermisosUsuarios.SelectedIndexChanged += new System.EventHandler(this.cboUsuarios_SelectedIndexChanged);
            // 
            // frmPermisosUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 461);
            this.Controls.Add(this.Btn_Refrescar_PermisosUsuarios);
            this.Controls.Add(this.Btn_Quitar_PermisosUsuarios);
            this.Controls.Add(this.Btn_Asignar_PermisosUsuarios);
            this.Controls.Add(this.ListBox_Disponibles_PermisosUsuarios);
            this.Controls.Add(this.Lbl_Usuarios_PermisosUsuarios);
            this.Controls.Add(this.TreeView_Asignados_PermisosUsuarios);
            this.Controls.Add(this.ComboBox_Usuario_PermisosUsuarios);
            this.MaximumSize = new System.Drawing.Size(770, 500);
            this.MinimumSize = new System.Drawing.Size(770, 500);
            this.Name = "frmPermisosUsuarios";
            this.Text = "Asignar Permisos";
            this.Load += new System.EventHandler(this.frmPermisosUsuarios_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_Refrescar_PermisosUsuarios;
        private System.Windows.Forms.Button Btn_Quitar_PermisosUsuarios;
        private System.Windows.Forms.Button Btn_Asignar_PermisosUsuarios;
        private System.Windows.Forms.ListBox ListBox_Disponibles_PermisosUsuarios;
        private System.Windows.Forms.Label Lbl_Usuarios_PermisosUsuarios;
        private System.Windows.Forms.TreeView TreeView_Asignados_PermisosUsuarios;
        private System.Windows.Forms.ComboBox ComboBox_Usuario_PermisosUsuarios;
    }
}