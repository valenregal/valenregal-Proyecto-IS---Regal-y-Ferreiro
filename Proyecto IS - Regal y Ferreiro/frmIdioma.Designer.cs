namespace Proyecto_IS___Regal_y_Ferreiro
{
    partial class frmIdioma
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
            this.ComboBox_SeleccionIdioma_Idioma = new System.Windows.Forms.ComboBox();
            this.btn_CambiarIdioma_Idioma = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ComboBox_SeleccionIdioma_Idioma
            // 
            this.ComboBox_SeleccionIdioma_Idioma.FormattingEnabled = true;
            this.ComboBox_SeleccionIdioma_Idioma.Location = new System.Drawing.Point(12, 17);
            this.ComboBox_SeleccionIdioma_Idioma.Name = "ComboBox_SeleccionIdioma_Idioma";
            this.ComboBox_SeleccionIdioma_Idioma.Size = new System.Drawing.Size(188, 21);
            this.ComboBox_SeleccionIdioma_Idioma.TabIndex = 6;
            // 
            // btn_CambiarIdioma_Idioma
            // 
            this.btn_CambiarIdioma_Idioma.Location = new System.Drawing.Point(204, 11);
            this.btn_CambiarIdioma_Idioma.Margin = new System.Windows.Forms.Padding(2);
            this.btn_CambiarIdioma_Idioma.Name = "btn_CambiarIdioma_Idioma";
            this.btn_CambiarIdioma_Idioma.Size = new System.Drawing.Size(188, 29);
            this.btn_CambiarIdioma_Idioma.TabIndex = 5;
            this.btn_CambiarIdioma_Idioma.Text = "Cambiar Idioma";
            this.btn_CambiarIdioma_Idioma.UseVisualStyleBackColor = true;
            this.btn_CambiarIdioma_Idioma.Click += new System.EventHandler(this.btn_CambiarIdioma_Idioma_Click);
            // 
            // frmIdioma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(404, 63);
            this.Controls.Add(this.ComboBox_SeleccionIdioma_Idioma);
            this.Controls.Add(this.btn_CambiarIdioma_Idioma);
            this.MaximumSize = new System.Drawing.Size(420, 102);
            this.MinimumSize = new System.Drawing.Size(420, 102);
            this.Name = "frmIdioma";
            this.Text = "Idioma";
            this.Load += new System.EventHandler(this.frmIdioma_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox ComboBox_SeleccionIdioma_Idioma;
        private System.Windows.Forms.Button btn_CambiarIdioma_Idioma;
    }
}