using System;
using System.Data;
using System.Windows.Forms;
using Negocio;

namespace Deposito
{
    public partial class frmVerCotizaciones : Form
    {
        public frmVerCotizaciones()
        {
            InitializeComponent();
        }

        private void frmVerCotizaciones_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;
            filtrar();
        }

        private void filtrar()
        {
            Bs_Cotizacion.filtrardgv(dgvCotizaciones, txtfiltro.Text.Trim(), dtpDesde.Value, dtpHasta.Value);
            dgvDetalles.DataSource = null;
            txttotal.Clear();
        }

        private long? seleccionada()
        {
            if (dgvCotizaciones.CurrentRow == null)
            {
                return null;
            }

            return Convert.ToInt64(dgvCotizaciones.CurrentRow.Cells["Id"].Value);
        }

        private void dgvCotizaciones_SelectionChanged(object sender, EventArgs e)
        {
            long? id = seleccionada();
            if (id == null)
            {
                return;
            }

            Bs_Cotizacion.llenardgvdetalles(dgvDetalles, id.Value);
            txttotal.Text = string.Format("{0:N2}", Convert.ToDecimal(dgvCotizaciones.CurrentRow.Cells["Total"].Value));
        }

        private void btnfiltrar_Click(object sender, EventArgs e)
        {
            filtrar();
        }

        private void txtfiltro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                filtrar();
            }
        }

        private void btnreimprimir_Click(object sender, EventArgs e)
        {
            long? id = seleccionada();
            if (id == null)
            {
                MessageBox.Show(this, "Seleccione una cotizacion", "Reimprimir", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Entidad.COTIZACION cotizacion = Bs_Cotizacion.obtener(id.Value);
                DataSet ds = new dsReportes();
                int i = 1;
                foreach (Entidad.COTIZACIONDETA d in Bs_Cotizacion.obtenerDetalles(id.Value))
                {
                    DataRow dr = ds.Tables["dtPedido"].NewRow();
                    dr["ID"] = i++;
                    dr["DESCRIPCION"] = d.DESCRIPCION + (string.IsNullOrEmpty(d.DETALLESAB) ? "" : "(" + d.DETALLESAB + ")");
                    dr["CANTIDAD"] = d.CANTIDAD;
                    dr["PRECIO"] = string.Format("{0:N2}", d.PRECIO);
                    dr["SUBTOTAL"] = string.Format("{0:N2}", d.SUBTOTAL);
                    ds.Tables["dtPedido"].Rows.Add(dr);
                }

                rptCotizacion informe = new rptCotizacion();
                informe.SetDataSource(ds.Tables["dtPedido"]);
                informe.SetParameterValue("npedido", cotizacion.ID);
                informe.SetParameterValue("fecha", cotizacion.FECHA.Date);
                informe.SetParameterValue("cliente", cotizacion.CLIENTE);
                frmVerReportes reporte = new frmVerReportes();
                reporte.crystalReportViewer1.ReportSource = informe;
                reporte.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al generar el reporte", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            long? id = seleccionada();
            if (id == null)
            {
                MessageBox.Show(this, "Seleccione una cotizacion", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, "Desea eliminar esta cotizacion?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes
                && Bs_Cotizacion.eliminarCotizacion(id.Value))
            {
                filtrar();
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
