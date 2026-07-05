using BE;
using BLL;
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
    public partial class frmBitacora : BaseForm
    {
        public Usuario usuario_logueado;
        Bitacora_BLL BLL_bitacora = new Bitacora_BLL();
        Bitacora bitacora;
        public frmBitacora()
        {
            InitializeComponent();

            DataGridView_Bitacora.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Carga del enum: TiposdeOperacion en la bitacora para usarlo como filtro

            var tipos = Enum.GetValues(typeof(TiposDeOperacion))
                                .Cast<TiposDeOperacion>()
                                .Select(t => new { Text = t.ToString(), Value = (TiposDeOperacion?)t })
                                .ToList();

            tipos.Insert(0, new { Text = "(Todos)", Value = (TiposDeOperacion?)null });

            ComboBox_TipoOperacion_Bitacora.DisplayMember = "Text";
            ComboBox_TipoOperacion_Bitacora.ValueMember = "Value";
            ComboBox_TipoOperacion_Bitacora.DataSource = tipos;
        }

        private void Btn_CargarBitacora_Bitacora_Click(object sender, EventArgs e)
        {
            MostrarMovimientos();
        }

        private void frmBitacora_Load(object sender, EventArgs e)
        {
            DatePicker_FechaOperacion_Bitacora.Enabled = false;

            BLL_bitacora.Registrar_Operacion(usuario_logueado, 2);
            CargarDataGridView();
        }

        private void ChBox_FechaOperacion_Bitacora_CheckedChanged(object sender, EventArgs e)
        {
            if (ChBox_FechaOperacion_Bitacora.Checked == true)
            {
                DatePicker_FechaOperacion_Bitacora.Enabled = true;
            }
            else
            {
                DatePicker_FechaOperacion_Bitacora.Enabled = false;
            }
        }

        private void Btn_Refresh_Bitacora_Click(object sender, EventArgs e)
        {
            CargarDataGridView();
        }

        public void CargarDataGridView()
        {
            bitacora = BLL_bitacora.Consultar_Operacion();

            DataGridView_Bitacora.DataSource = bitacora.operaciones_bitacora;
            DataGridView_Bitacora.Columns["Num_Tipo_Operacion"].Visible = false;
        }

        public void MostrarMovimientos()
        {
            DataGridView_Bitacora.DataSource = null;
            DataGridView_Bitacora.Rows.Clear();

            /* Se crea un id temporal para el filtrado que sale del textbox 
             * correspondiente,se le sacan los espacios en blanco y se guarda 
             * el idTmp.
             */

            int idTmp;
            bool filtraId = int.TryParse(TxtBox_IDOperacion_Bitacora.Text.Trim(), out idTmp);

            string usuarioTxt = TxtBox_Usuario_Bitacora.Text?.Trim();

            DataGridView_Bitacora.DataSource = (from o in bitacora.operaciones_bitacora
                                                where (!filtraId || o.ID_Operacion == idTmp)
                                                   && (string.IsNullOrWhiteSpace(usuarioTxt) ||
                                                       (o.Usuario?.Nombre ?? "").IndexOf(usuarioTxt,
                                                          StringComparison.OrdinalIgnoreCase) >= 0)
                                                   && (!(ComboBox_TipoOperacion_Bitacora.SelectedValue is TiposDeOperacion tsel)
                                                          || o.Tipo_Operacion == tsel)
                                                   && (!ChBox_FechaOperacion_Bitacora.Checked
                                                          || o.Fecha_Operacion.Date == DatePicker_FechaOperacion_Bitacora.Value.Date)
                                                orderby o.Fecha_Operacion descending
                                                select o).ToList();

            DataGridView_Bitacora.Columns["Num_Tipo_Operacion"].Visible = false;
        }
    }
}
