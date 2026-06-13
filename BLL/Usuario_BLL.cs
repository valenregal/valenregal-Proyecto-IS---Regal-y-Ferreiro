using BE;
using DAL;
using Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BLL
{
    public class Usuario_BLL
    {
        public Usuario_Mapper mapper = new Usuario_Mapper();

        public bool Logueo(Usuario usuario)
        {
            Usuario usuarioValidado = mapper.ObtenerUsuarioPorCredenciales(usuario);

            if (usuarioValidado == null)
            {

                DialogResult result = MessageBox.Show(
                      "Credenciales incorrectas",
                      " ",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Error
                );

                return false;
            }
            else
            {
                if (SessionManager.GetInstance() == null)
                {
                    DialogResult result = MessageBox.Show(
                          "Ya hay una sesión iniciada",
                          " ",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Error
                    );
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
    }
}
