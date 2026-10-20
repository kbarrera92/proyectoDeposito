using System;
using System.Windows.Forms;
using Negocio;

namespace Deposito
{
    public partial class frmPrestamosToneles : Form
    {
        public frmPrestamosToneles()
        {
            InitializeComponent();
        }

        private void frmPrestamosToneles_Load(object sender, EventArgs e)
        {
            nudTotal.Value = Bs_Tonel.obtenerTotal();
            cmbFiltro.SelectedIndex = Bs_Tonel.FILTRO_PENDIENTES;
            actualizarContadores();
        }

        private void actualizarContadores()
        {
            lblPrestados.Text = "Prestados: " + Bs_Tonel.obtenerPrestados();
            lblDisponibles.Text = "Disponibles: " + Bs_Tonel.obtenerDisponibles();
        }

        private void cargarPrestamos()
        {
            Bs_Tonel.llenardgv(dgvPrestamos, cmbFiltro.SelectedIndex);

            if (dgvPrestamos.Columns.Count > 0)
            {
                dgvPrestamos.Columns["FechaPrestamo"].HeaderText = "Fecha préstamo";
                dgvPrestamos.Columns["FechaPrestamo"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvPrestamos.Columns["FechaRecogido"].HeaderText = "Fecha recogido";
                dgvPrestamos.Columns["FechaRecogido"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            actualizarBotonRecogido();
        }

        private void actualizarBotonRecogido()
        {
            btnRecogido.Enabled = dgvPrestamos.CurrentRow != null
                && dgvPrestamos.CurrentRow.Cells["Estado"].Value.ToString() == "Pendiente";
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            cargarPrestamos();
        }

        private void dgvPrestamos_SelectionChanged(object sender, EventArgs e)
        {
            actualizarBotonRecogido();
        }

        private void btnGuardarTotal_Click(object sender, EventArgs e)
        {
            if (Bs_Tonel.actualizarTotal((int)nudTotal.Value))
            {
                MessageBox.Show(this, "Total de toneles actualizado", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, "El total no puede ser menor a los toneles prestados actualmente (" + Bs_Tonel.obtenerPrestados() + ")", "Total inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudTotal.Value = Bs_Tonel.obtenerTotal();
            }

            actualizarContadores();
        }

        private void btnRecogido_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow == null)
            {
                return;
            }

            int id = int.Parse(dgvPrestamos.CurrentRow.Cells["Id"].Value.ToString());
            string cliente = dgvPrestamos.CurrentRow.Cells["Cliente"].Value.ToString();
            string cantidad = dgvPrestamos.CurrentRow.Cells["Cantidad"].Value.ToString();

            if (MessageBox.Show(this, "Marcar como recogidos " + cantidad + " tonel(es) de " + cliente + "?", "Recoger", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (!Bs_Tonel.marcarRecogido(id))
                {
                    MessageBox.Show(this, "No se pudo marcar el préstamo como recogido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                cargarPrestamos();
                actualizarContadores();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
