namespace Proyecto_IS___Regal_y_Ferreiro
{
    partial class frmMenu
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ToolStrip_Servicios_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_Productos_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_Carga_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_Historial_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_Permisos_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_NuevoPermiso_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_AsignarPermiso_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_NuevoUsuario_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_Administrador_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_Bitacora_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_NuevoIdioma_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_Ajustes_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip_Idioma_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStrip_Servicios_Menu,
            this.ToolStrip_Administrador_Menu,
            this.ToolStrip_Ajustes_Menu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ToolStrip_Servicios_Menu
            // 
            this.ToolStrip_Servicios_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStrip_Productos_Menu,
            this.ToolStrip_Permisos_Menu});
            this.ToolStrip_Servicios_Menu.Name = "ToolStrip_Servicios_Menu";
            this.ToolStrip_Servicios_Menu.Size = new System.Drawing.Size(81, 24);
            this.ToolStrip_Servicios_Menu.Text = "Servicios";
            // 
            // ToolStrip_Productos_Menu
            // 
            this.ToolStrip_Productos_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStrip_Carga_Menu,
            this.ToolStrip_Historial_Menu});
            this.ToolStrip_Productos_Menu.Name = "ToolStrip_Productos_Menu";
            this.ToolStrip_Productos_Menu.Size = new System.Drawing.Size(158, 26);
            this.ToolStrip_Productos_Menu.Text = "Productos";
            // 
            // ToolStrip_Carga_Menu
            // 
            this.ToolStrip_Carga_Menu.Name = "ToolStrip_Carga_Menu";
            this.ToolStrip_Carga_Menu.Size = new System.Drawing.Size(148, 26);
            this.ToolStrip_Carga_Menu.Text = "Carga";
            this.ToolStrip_Carga_Menu.Click += new System.EventHandler(this.ToolStrip_Carga_Menu_Click);
            // 
            // ToolStrip_Historial_Menu
            // 
            this.ToolStrip_Historial_Menu.Name = "ToolStrip_Historial_Menu";
            this.ToolStrip_Historial_Menu.Size = new System.Drawing.Size(148, 26);
            this.ToolStrip_Historial_Menu.Text = "Historial";
            this.ToolStrip_Historial_Menu.Click += new System.EventHandler(this.ToolStrip_Historial_Menu_Click);
            // 
            // ToolStrip_Permisos_Menu
            // 
            this.ToolStrip_Permisos_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStrip_NuevoPermiso_Menu,
            this.ToolStrip_AsignarPermiso_Menu,
            this.ToolStrip_NuevoUsuario_Menu});
            this.ToolStrip_Permisos_Menu.Name = "ToolStrip_Permisos_Menu";
            this.ToolStrip_Permisos_Menu.Size = new System.Drawing.Size(158, 26);
            this.ToolStrip_Permisos_Menu.Text = "Permisos";
            // 
            // ToolStrip_NuevoPermiso_Menu
            // 
            this.ToolStrip_NuevoPermiso_Menu.Name = "ToolStrip_NuevoPermiso_Menu";
            this.ToolStrip_NuevoPermiso_Menu.Size = new System.Drawing.Size(198, 26);
            this.ToolStrip_NuevoPermiso_Menu.Text = "Nuevo Permiso";
            this.ToolStrip_NuevoPermiso_Menu.Click += new System.EventHandler(this.ToolStrip_NuevoPermiso_Menu_Click);
            // 
            // ToolStrip_AsignarPermiso_Menu
            // 
            this.ToolStrip_AsignarPermiso_Menu.Name = "ToolStrip_AsignarPermiso_Menu";
            this.ToolStrip_AsignarPermiso_Menu.Size = new System.Drawing.Size(198, 26);
            this.ToolStrip_AsignarPermiso_Menu.Text = "Asignar Permiso";
            this.ToolStrip_AsignarPermiso_Menu.Click += new System.EventHandler(this.ToolStrip_AsignarPermiso_Menu_Click);
            // 
            // ToolStrip_NuevoUsuario_Menu
            // 
            this.ToolStrip_NuevoUsuario_Menu.Name = "ToolStrip_NuevoUsuario_Menu";
            this.ToolStrip_NuevoUsuario_Menu.Size = new System.Drawing.Size(198, 26);
            this.ToolStrip_NuevoUsuario_Menu.Text = "Nuevo Usuario";
            this.ToolStrip_NuevoUsuario_Menu.Click += new System.EventHandler(this.ToolStrip_NuevoUsuario_Menu_Click);
            // 
            // ToolStrip_Administrador_Menu
            // 
            this.ToolStrip_Administrador_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStrip_Bitacora_Menu,
            this.ToolStrip_NuevoIdioma_Menu});
            this.ToolStrip_Administrador_Menu.Name = "ToolStrip_Administrador_Menu";
            this.ToolStrip_Administrador_Menu.Size = new System.Drawing.Size(118, 24);
            this.ToolStrip_Administrador_Menu.Text = "Administrador";
            // 
            // ToolStrip_Bitacora_Menu
            // 
            this.ToolStrip_Bitacora_Menu.Name = "ToolStrip_Bitacora_Menu";
            this.ToolStrip_Bitacora_Menu.Size = new System.Drawing.Size(186, 26);
            this.ToolStrip_Bitacora_Menu.Text = "Bitacora";
            this.ToolStrip_Bitacora_Menu.Click += new System.EventHandler(this.ToolStrip_Bitacora_Menu_Click);
            // 
            // ToolStrip_NuevoIdioma_Menu
            // 
            this.ToolStrip_NuevoIdioma_Menu.Name = "ToolStrip_NuevoIdioma_Menu";
            this.ToolStrip_NuevoIdioma_Menu.Size = new System.Drawing.Size(186, 26);
            this.ToolStrip_NuevoIdioma_Menu.Text = "Nuevo Idioma";
            this.ToolStrip_NuevoIdioma_Menu.Click += new System.EventHandler(this.ToolStrip_NuevoIdioma_Menu_Click);
            // 
            // ToolStrip_Ajustes_Menu
            // 
            this.ToolStrip_Ajustes_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStrip_Idioma_Menu});
            this.ToolStrip_Ajustes_Menu.Name = "ToolStrip_Ajustes_Menu";
            this.ToolStrip_Ajustes_Menu.Size = new System.Drawing.Size(70, 24);
            this.ToolStrip_Ajustes_Menu.Text = "Ajustes";
            // 
            // ToolStrip_Idioma_Menu
            // 
            this.ToolStrip_Idioma_Menu.Name = "ToolStrip_Idioma_Menu";
            this.ToolStrip_Idioma_Menu.Size = new System.Drawing.Size(139, 26);
            this.ToolStrip_Idioma_Menu.Text = "Idioma";
            this.ToolStrip_Idioma_Menu.Click += new System.EventHandler(this.ToolStrip_Idioma_Menu_Click);
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMenu_FormClosing);
            this.Load += new System.EventHandler(this.frmMenu_Load);
            this.Enter += new System.EventHandler(this.frmMenu_Enter);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Servicios_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Administrador_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Bitacora_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_NuevoIdioma_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Productos_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Carga_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Historial_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Permisos_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_NuevoPermiso_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_AsignarPermiso_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_NuevoUsuario_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Ajustes_Menu;
        private System.Windows.Forms.ToolStripMenuItem ToolStrip_Idioma_Menu;
    }
}