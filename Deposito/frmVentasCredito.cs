using Negocio;
using System;
using System.Windows.Forms;

namespace Deposito
{
    public partial class frmVentasCredito : Form
    {
        public frmVentasCredito()
        {
            InitializeComponent();
        }

        private void frmVentasCredito_Load(object sender, EventArgs e)
        {
            Negocio.Bs_Venta.verventascredito(dataGridView1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            if (dataGridView1.CurrentRow.Cells[6].Value.ToString() == "Cobrada")
            {
                MessageBox.Show("La venta ya fue cobrada", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idVenta = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            decimal saldo = Bs_Venta.getsaldoventacredito(idVenta);

            if (saldo <= 0)
            {
                MessageBox.Show("La venta no tiene saldo pendiente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var frm = new frmAbonoVentaCredito(idVenta, dataGridView1.CurrentRow.Cells[2].Value.ToString(), saldo))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Bs_Venta.verventascredito(dataGridView1);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            if (dataGridView1.CurrentRow.Cells[6].Value.ToString() == "Cobrada")
            {
                MessageBox.Show("La venta ya fue cobrada", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idVenta = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            decimal saldo = Bs_Venta.getsaldoventacredito(idVenta);

            if (MessageBox.Show(string.Format("¿Ya cobró el saldo de Q {0:N2} de esta venta?", saldo), "Cambiando", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Bs_Venta.cobrarventacredito(idVenta))
                {
                    //Entidad.MOVIMIENTO mov = new Entidad.MOVIMIENTO()
                    //{
                    //    FECHA = DateTime.Now.Date,
                    //    DESCRIPCION = "Pago de venta No. " + dataGridView1.CurrentRow.Cells[0].Value.ToString(),
                    //    TIPO = 1,
                    //    IMPORTE = decimal.Parse(dataGridView1.CurrentRow.Cells[3].Value.ToString())
                    //};

                    //if (Bs_Efectivo.crearNuevoMov(mov, new Entidad.DEPOSITOEntities1()))
                    //{
                    MessageBox.Show("Se guardó correctamente", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Bs_Venta.verventascredito(dataGridView1);
                    //}

                }
            }
        }
    }
}
