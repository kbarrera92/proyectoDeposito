using Negocio;
using Negocio.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Deposito
{
    public partial class frmDetalleAbonosSaldo : Form
    {
        private readonly DateTime ini;
        private readonly DateTime fin;

        public frmDetalleAbonosSaldo()
        {
            InitializeComponent();
        }

        public frmDetalleAbonosSaldo(DateTime ini, DateTime fin) : this()
        {
            this.ini = ini.Date;
            this.fin = fin.Date;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = this.ini == this.fin
                ? $"Abonos a saldo del {this.ini:dd/MM/yyyy}"
                : $"Abonos a saldo del {this.ini:dd/MM/yyyy} al {this.fin:dd/MM/yyyy}";
        }

        private void frmDetalleAbonosSaldo_Load(object sender, EventArgs e)
        {
            List<AbonoSaldoDTO> abonos;
            try
            {
                abonos = Bs_Pedido.obtenerAbonosSaldo(ini, fin);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el detalle de abonos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                abonos = new List<AbonoSaldoDTO>();
            }

            dataGridView1.DataSource = abonos;

            dataGridView1.Columns["IdAbono"].HeaderText = "No.";
            dataGridView1.Columns["Fecha"].HeaderText = "Fecha";
            dataGridView1.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["IdCliente"].Visible = false;
            dataGridView1.Columns["Cliente"].HeaderText = "Cliente";
            dataGridView1.Columns["Cliente"].FillWeight = 160;
            dataGridView1.Columns["Importe"].HeaderText = "Importe";
            dataGridView1.Columns["Importe"].DefaultCellStyle.Format = "N2";
            dataGridView1.Columns["Importe"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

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

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
