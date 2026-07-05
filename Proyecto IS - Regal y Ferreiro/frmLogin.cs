using BE;
using BLL;
using Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_IS___Regal_y_Ferreiro
{
    public partial class frmLogin : BaseForm
    {

        Bitacora_BLL bitacora = new Bitacora_BLL();

        
        public frmLogin()
        {
            InitializeComponent();
        }

        private void Btn_IniciarSesion_LogIn_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuario = new Usuario();
                usuario.Nombre = TxtBox_Nombre_LogIn.Text; 
                usuario.Password = Encriptador.Hash_md5(TxtBox_Contraseña_LogIn.Text).ToLower();

                Usuario_BLL usuario_BLL = new Usuario_BLL();

                if (string.IsNullOrWhiteSpace(TxtBox_Nombre_LogIn.Text) || string.IsNullOrWhiteSpace(TxtBox_Contraseña_LogIn.Text))
                {
                    MessageBox.Show("Debe completar ambos campos para iniciar sesión");
                }
                else
                {
                    if (usuario_BLL.Logueo(usuario) == true)
                    {
                        this.Hide();
                        frmMenu frmMenu = new frmMenu();
                        frmMenu.usuario_logueado = usuario;
                        frmMenu.Show();
                        bitacora.Registrar_Operacion(usuario, 0);
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing)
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
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            
        }

        
        
    }
}
