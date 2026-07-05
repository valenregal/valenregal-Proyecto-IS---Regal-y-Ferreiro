namespace Proyecto_IS___Regal_y_Ferreiro
{
    partial class frmHistorial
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
            this.Btn_RetornarModificacion_Historial = new System.Windows.Forms.Button();
            this.Lbl_Seleccionar_Historial = new System.Windows.Forms.Label();
            this.DataGridView_ModificacionesProducto_Historial = new System.Windows.Forms.DataGridView();
            this.DataGridView_Productos_Historial = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_ModificacionesProducto_Historial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Productos_Historial)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_RetornarModificacion_Historial
            // 
            this.Btn_RetornarModificacion_Historial.Location = new System.Drawing.Point(489, 10);
            this.Btn_RetornarModificacion_Historial.Margin = new System.Windows.Forms.Padding(2);
            this.Btn_RetornarModificacion_Historial.Name = "Btn_RetornarModificacion_Historial";
            this.Btn_RetornarModificacion_Historial.Size = new System.Drawing.Size(425, 30);
            this.Btn_RetornarModificacion_Historial.TabIndex = 8;
            this.Btn_RetornarModificacion_Historial.Text = "Retornar Cambio";
            this.Btn_RetornarModificacion_Historial.UseVisualStyleBackColor = true;
            this.Btn_RetornarModificacion_Historial.Click += new System.EventHandler(this.Btn_RetornarModificacion_Historial_Click);
            // 
            // Lbl_Seleccionar_Historial
            // 
            this.Lbl_Seleccionar_Historial.AutoSize = true;
            this.Lbl_Seleccionar_Historial.Location = new System.Drawing.Point(83, 18);
            this.Lbl_Seleccionar_Historial.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Seleccionar_Historial.Name = "Lbl_Seleccionar_Historial";
            this.Lbl_Seleccionar_Historial.Size = new System.Drawing.Size(213, 13);
            this.Lbl_Seleccionar_Historial.TabIndex = 7;
            this.Lbl_Seleccionar_Historial.Text = "Seleccionar el producto para ver su historial";
            // 
            // DataGridView_ModificacionesProducto_Historial
            // 
            this.DataGridView_ModificacionesProducto_Historial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_ModificacionesProducto_Historial.Location = new System.Drawing.Point(407, 43);
            this.DataGridView_ModificacionesProducto_Historial.Margin = new System.Windows.Forms.Padding(2);
            this.DataGridView_ModificacionesProducto_Historial.MultiSelect = false;
            this.DataGridView_ModificacionesProducto_Historial.Name = "DataGridView_ModificacionesProducto_Historial";
            this.DataGridView_ModificacionesProducto_Historial.ReadOnly = true;
            this.DataGridView_ModificacionesProducto_Historial.RowHeadersWidth = 51;
            this.DataGridView_ModificacionesProducto_Historial.RowTemplate.Height = 24;
            this.DataGridView_ModificacionesProducto_Historial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DataGridView_ModificacionesProducto_Historial.Size = new System.Drawing.Size(590, 318);
            this.DataGridView_ModificacionesProducto_Historial.TabIndex = 6;
            // 
            // DataGridView_Productos_Historial
            // 
            this.DataGridView_Productos_Historial.AllowUserToAddRows = false;
            this.DataGridView_Productos_Historial.AllowUserToDeleteRows = false;
            this.DataGridView_Productos_Historial.AllowUserToResizeColumns = false;
            this.DataGridView_Productos_Historial.AllowUserToResizeRows = false;
            this.DataGridView_Productos_Historial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Productos_Historial.Location = new System.Drawing.Point(10, 43);
            this.DataGridView_Productos_Historial.Margin = new System.Windows.Forms.Padding(2);
            this.DataGridView_Productos_Historial.MultiSelect = false;
            this.DataGridView_Productos_Historial.Name = "DataGridView_Productos_Historial";
            this.DataGridView_Productos_Historial.ReadOnly = true;
            this.DataGridView_Productos_Historial.RowHeadersWidth = 51;
            this.DataGridView_Productos_Historial.RowTemplate.Height = 24;
            this.DataGridView_Productos_Historial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DataGridView_Productos_Historial.Size = new System.Drawing.Size(355, 318);
            this.DataGridView_Productos_Historial.TabIndex = 5;
            this.DataGridView_Productos_Historial.RowHeaderMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DataGridView_Productos_Historial_RowHeaderMouseDoubleClick);
            // 
            // frmHistorial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 370);
            this.Controls.Add(this.Btn_RetornarModificacion_Historial);
            this.Controls.Add(this.Lbl_Seleccionar_Historial);
            this.Controls.Add(this.DataGridView_ModificacionesProducto_Historial);
            this.Controls.Add(this.DataGridView_Productos_Historial);
            this.MaximumSize = new System.Drawing.Size(1022, 409);
            this.MinimumSize = new System.Drawing.Size(1022, 409);
            this.Name = "frmHistorial";
            this.Text = "Historial de Productos";
            this.Load += new System.EventHandler(this.frmHistorial_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_ModificacionesProducto_Historial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Productos_Historial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_RetornarModificacion_Historial;
        private System.Windows.Forms.Label Lbl_Seleccionar_Historial;
        private System.Windows.Forms.DataGridView DataGridView_ModificacionesProducto_Historial;
        private System.Windows.Forms.DataGridView DataGridView_Productos_Historial;
    }
}