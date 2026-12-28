using Negocio;
using Negocio.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Deposito
{
    public partial class frmDetalleAbonosCxP : Form
    {
        private readonly DateTime ini;
        private readonly DateTime fin;

        public frmDetalleAbonosCxP()
        {
            InitializeComponent();
        }

        public frmDetalleAbonosCxP(DateTime ini, DateTime fin) : this()
        {
            this.ini = ini.Date;
            this.fin = fin.Date;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = this.ini == this.fin
                ? $"Abonos CxP del {this.ini:dd/MM/yyyy}"
                : $"Abonos CxP del {this.ini:dd/MM/yyyy} al {this.fin:dd/MM/yyyy}";
        }

        private void frmDetalleAbonosCxP_Load(object sender, EventArgs e)
        {
            List<AbonoCxpDTO> abonos;
            try
            {
                abonos = Bs_Compra.obtenerAbonosCxp(ini, fin);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el detalle de abonos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                abonos = new List<AbonoCxpDTO>();
            }

            dataGridView1.DataSource = abonos;

            dataGridView1.Columns["IdAbono"].HeaderText = "No.";
            dataGridView1.Columns["Fecha"].HeaderText = "Fecha";
            dataGridView1.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["IdCuenta"].HeaderText = "Cuenta";
            dataGridView1.Columns["Proveedor"].HeaderText = "Proveedor";
            dataGridView1.Columns["DocumentoCompra"].HeaderText = "Documento";
            dataGridView1.Columns["NoRecibo"].HeaderText = "No. recibo";
            dataGridView1.Columns["Importe"].HeaderText = "Importe";
            dataGridView1.Columns["Importe"].DefaultCellStyle.Format = "N2";
            dataGridView1.Columns["Importe"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["Proveedor"].FillWeight = 160;

            if (abonos.Count == 0)
            {
                lblResumen.Text = "No hay abonos en el período";
            }
            else
            {
                lblResumen.Text = string.Format("{0} registro{1} — Total Q {2:N2}",
                    abonos.Count, abonos.Count == 1 ? "" : "s", abonos.Sum(a => a.Importe));
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var abono = dataGridView1.Rows[e.RowIndex].DataBoundItem as AbonoCxpDTO;
            if (abono == null || !abono.IdCuenta.HasValue) return;

            using (var frm = new frmVerAbonosCxP(abono.IdCuenta.Value, abono.Proveedor))
            {
                frm.ShowDialog(this);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
