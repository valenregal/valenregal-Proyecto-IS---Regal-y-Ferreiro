using BE;
using BLL;
using Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_IS___Regal_y_Ferreiro
{
    public partial class frmMenu : Form
    {
        public Usuario usuario_logueado;
        Bitacora_BLL bitacora = new Bitacora_BLL();
        private bool _confirmedExit = false;
        public frmMenu()
        {
            InitializeComponent();
        }

        private void ToolStrip_Bitacora_Menu_Click(object sender, EventArgs e)
        {
            frmBitacora frmBitacora = new frmBitacora();
            frmBitacora.MdiParent = this;
            frmBitacora.usuario_logueado = usuario_logueado;
            frmBitacora.Show();
        }

        //Manejo de evento para cerrar sesion y aplicación cuando se cierra el menú. 

        private void frmMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_confirmedExit || e.CloseReason != CloseReason.UserClosing)
            {
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show(
                  "¿Está seguro que desea cerrar la aplicación?",
                  "Confirmación",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    _confirmedExit = true;
                    SessionManager.LogOut();
                    bitacora.Registrar_Operacion(usuario_logueado, 1);
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
