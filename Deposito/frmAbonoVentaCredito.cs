using Negocio;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace Deposito
{
    public partial class frmAbonoVentaCredito : Form
    {
        private readonly int _idVenta;
        private readonly decimal _saldo;

        public frmAbonoVentaCredito(int idVenta, string concepto, decimal saldo)
        {
            InitializeComponent();
            _idVenta = idVenta;
            _saldo = saldo;
            txtventa.Text = idVenta.ToString();
            txtconcepto.Text = concepto;
            txtsaldo.Text = string.Format("Q {0:N2}", saldo);
        }

        private void frmAbonoVentaCredito_Load(object sender, EventArgs e)
        {
            txtimporte.Select();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtimporte.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal importe) || importe <= 0)
            {
                MessageBox.Show(this, "Ingrese un importe válido mayor a cero", "Datos incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtimporte.Focus();
                txtimporte.SelectAll();
                return;
            }

            importe = Math.Round(importe, 2);

            if (importe > _saldo)
            {
                MessageBox.Show(this, "El abono es mayor al saldo pendiente", "Datos incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtimporte.Focus();
                txtimporte.SelectAll();
                return;
            }

            if (!Bs_Venta.abonarventacredito(_idVenta, importe, Bs_Usuario.usuarioActual))
            {
                MessageBox.Show(this, "Hubo un error al grabar el abono", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(this, "Abono registrado correctamente", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
