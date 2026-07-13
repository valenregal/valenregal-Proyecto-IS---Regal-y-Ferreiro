using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BLL;
using Servicios;


namespace Proyecto_IS___Regal_y_Ferreiro
{
    public partial class frmMenu : BaseForm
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

        private void ToolStrip_NuevoIdioma_Menu_Click(object sender, EventArgs e)
        {
            frmCargaIdioma frmCargaIdioma = new frmCargaIdioma();
            frmCargaIdioma.MdiParent = this;
            frmCargaIdioma.usuario_logueado = usuario_logueado;
            frmCargaIdioma.Show();
        }

        private void ToolStrip_Carga_Menu_Click(object sender, EventArgs e)
        {
            frmCarga frmCarga = new frmCarga();
            frmCarga.MdiParent = this;
            frmCarga.usuario_logueado = usuario_logueado;
            frmCarga.Show();
        }

        private void ToolStrip_Historial_Menu_Click(object sender, EventArgs e)
        {
            frmHistorial frmHistorial = new frmHistorial();
            frmHistorial.MdiParent = this;
            frmHistorial.usuario_logueado = usuario_logueado;
            frmHistorial.Show();
        }

        private void ToolStrip_NuevoPermiso_Menu_Click(object sender, EventArgs e)
        {
            frmPermisos frmPermisos = new frmPermisos();
            frmPermisos.MdiParent = this;
            frmPermisos.usuario_logueado = usuario_logueado;
            frmPermisos.Show();
        }

        private void ToolStrip_AsignarPermiso_Menu_Click(object sender, EventArgs e)
        {
            frmPermisosUsuarios frmPermisosUsuarios = new frmPermisosUsuarios();
            frmPermisosUsuarios.MdiParent = this;
            frmPermisosUsuarios.usuario_logueado = usuario_logueado;
            frmPermisosUsuarios.Show();
        }

        private void ToolStrip_Idioma_Menu_Click(object sender, EventArgs e)
        {
            frmIdioma frmIdioma = new frmIdioma();
            frmIdioma.MdiParent = this;
            frmIdioma.usuario_logueado = usuario_logueado;
            frmIdioma.Show();
        }

        private void ToolStrip_NuevoUsuario_Menu_Click(object sender, EventArgs e)
        {

        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            try
            {
                VerificarDigito();
                OcultarComposite();


            }
            catch (Exception)
            {

                throw;
            }
        }

        public void OcultarComposite()
        {
            Usuario_BLL usuarioBLL = new Usuario_BLL();

            bool tieneAccesso = usuarioBLL.TienePermiso(SessionManager.UsuarioActual, "Acceso_Bitacora");

            if (tieneAccesso == false)
            {
                ToolStrip_Bitacora_Menu.Visible = false;
            }
            else
            {
                ToolStrip_Bitacora_Menu.Visible = true;
            }
        }
        private void VerificarDigito()
        {
            VerificadorBLL verificador = new VerificadorBLL();
            List<string> errores = verificador.VerificarIntegridad();

            if (errores.Count > 0)
            {

                string mensajeError = string.Join("\n", errores);
                Usuario_BLL usuarioBLL = new Usuario_BLL();

                bool tieneAccesso = usuarioBLL.TienePermiso(SessionManager.UsuarioActual, "Verificador");

                if (tieneAccesso == true)
                {
                    DialogResult result = MessageBox.Show(
                        "⚠️ ALERTA DE SEGURIDAD ⚠️\n\n" +
                        "La base de datos ha sido alterada externamente:\n" +
                        mensajeError + "\n\n" +
                        "Opciones:\n" +
                        "SI: RESTAURAR una copia de seguridad (Recomendado).\n" +
                        "NO: RECALCULAR dígitos (Aceptar cambios como válidos).\n" +
                        "CANCELAR: Salir del sistema.",
                        "Falla de Integridad",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Error
                    );

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            string rutaBackup = @"C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\Backup\Proyecto IS - Regal y Ferreiro 2.bak";


                            Backup_BLL backupBLL = new Backup_BLL();


                            if (!System.IO.File.Exists(rutaBackup))
                            {
                                MessageBox.Show("No se encontró el archivo de respaldo en la ruta esperada:\n" + rutaBackup, "Error de Archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                Application.Exit();
                                return;
                            }


                            backupBLL.RealizarRestore(rutaBackup);

                            MessageBox.Show("Base de datos restaurada exitosamente.\nLa aplicación se reiniciará para aplicar los cambios.");


                            Application.Restart();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error crítico al restaurar: " + ex.Message);
                        }
                    }
                    else if (result == DialogResult.No)
                    {
                        verificador.RecalcularTodosYGuardar();
                        MessageBox.Show("Dígitos recalculados. Se asume la nueva integridad.");
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
                else
                {

                    MessageBox.Show("Error de integridad detectado. Contacte al administrador.");
                    Application.Exit();
                }
                return;
            }
        }

        private void frmMenu_Enter(object sender, EventArgs e)
        {
            OcultarComposite();
        }
    }
}
