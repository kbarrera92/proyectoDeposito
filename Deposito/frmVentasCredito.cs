using Negocio;
using Negocio.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Deposito
{
    public partial class frmVentasCredito : frmBase
    {
        private const int DiasAtencion = 15;
        private const int DiasCritico = 30;

        private static readonly Color ColorNormal = Color.FromArgb(31, 41, 55);
        private static readonly Color ColorCritico = Color.FromArgb(185, 28, 28);
        private static readonly Color ColorAtencion = Color.FromArgb(180, 83, 9);

        private List<VentaCreditoDTO> ventas = new List<VentaCreditoDTO>();
        private bool cargando;
        private string columnaOrden;
        private bool ordenAscendente = true;

        public frmVentasCredito()
        {
            InitializeComponent();
        }

        private void frmVentasCredito_Load(object sender, EventArgs e)
        {
            cargando = true;
            dtphasta.Value = DateTime.Today;
            dtpdesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            cargando = false;

            configurarColumnas();
            cargarVentas(null);
        }

        private void configurarColumnas()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            agregarColumna("IdVenta", "No. venta", 65, null, DataGridViewContentAlignment.MiddleCenter);
            agregarColumna("Fecha", "Fecha", 80, "dd/MM/yyyy", DataGridViewContentAlignment.MiddleCenter);
            agregarColumna("Concepto", "Concepto", 220, null, DataGridViewContentAlignment.MiddleLeft);
            agregarColumna("Total", "Total", 85, "N2", DataGridViewContentAlignment.MiddleRight);
            agregarColumna("Abonado", "Abonado", 85, "N2", DataGridViewContentAlignment.MiddleRight);
            agregarColumna("Saldo", "Saldo", 85, "N2", DataGridViewContentAlignment.MiddleRight);
            agregarColumna("DiasPendiente", "Dias", 50, null, DataGridViewContentAlignment.MiddleCenter);
            agregarColumna("Estado", "Estado", 75, null, DataGridViewContentAlignment.MiddleCenter);
            agregarColumna("FechaCobro", "Fecha cobro", 80, "dd/MM/yyyy", DataGridViewContentAlignment.MiddleCenter);

            foreach (DataGridViewColumn columna in dataGridView1.Columns)
            {
                columna.SortMode = DataGridViewColumnSortMode.Programmatic;
            }
        }

        private void agregarColumna(string propiedad, string encabezado, float peso, string formato, DataGridViewContentAlignment alineacion)
        {
            var columna = new DataGridViewTextBoxColumn
            {
                DataPropertyName = propiedad,
                Name = propiedad,
                HeaderText = encabezado,
                FillWeight = peso
            };
            columna.DefaultCellStyle.Alignment = alineacion;
            if (formato != null)
            {
                columna.DefaultCellStyle.Format = formato;
            }
            dataGridView1.Columns.Add(columna);
        }

        // Consulta a la base de datos: solo pendientes, mas las cobradas del rango si se pide
        private void cargarVentas(int? idSeleccionar)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                ventas = Bs_Venta.obtenerventascredito(chkcobradas.Checked, dtpdesde.Value, dtphasta.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudieron cargar las ventas al crédito: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            aplicarFiltro(idSeleccionar);
        }

        // Filtro y orden en memoria sobre lo ya cargado
        private void aplicarFiltro(int? idSeleccionar)
        {
            int? idActual = idSeleccionar ?? ventaSeleccionada()?.IdVenta;
            string texto = txtbuscar.Text.Trim();

            IEnumerable<VentaCreditoDTO> consulta = ventas;
            if (texto.Length > 0)
            {
                consulta = consulta.Where(v =>
                    v.Concepto.IndexOf(texto, StringComparison.CurrentCultureIgnoreCase) >= 0
                    || v.IdVenta.ToString().Contains(texto));
            }

            var lista = ordenar(consulta).ToList();

            dataGridView1.SuspendLayout();
            dataGridView1.DataSource = lista;
            if (idActual.HasValue)
            {
                seleccionarVenta(idActual.Value);
            }
            dataGridView1.ResumeLayout();
            mostrarDetalle();
            actualizarResumen(lista);
        }

        private IEnumerable<VentaCreditoDTO> ordenar(IEnumerable<VentaCreditoDTO> consulta)
        {
            if (columnaOrden == null) return consulta;

            Func<VentaCreditoDTO, object> clave;
            switch (columnaOrden)
            {
                case "IdVenta": clave = v => v.IdVenta; break;
                case "Fecha": clave = v => v.Fecha ?? DateTime.MinValue; break;
                case "Concepto": clave = v => v.Concepto; break;
                case "Total": clave = v => v.Total; break;
                case "Abonado": clave = v => v.Abonado; break;
                case "Saldo": clave = v => v.Saldo; break;
                case "DiasPendiente": clave = v => v.DiasPendiente ?? -1; break;
                case "Estado": clave = v => v.Estado; break;
                case "FechaCobro": clave = v => v.FechaCobro ?? DateTime.MinValue; break;
                default: return consulta;
            }
            return ordenAscendente ? consulta.OrderBy(clave) : consulta.OrderByDescending(clave);
        }

        private void seleccionarVenta(int idVenta)
        {
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                var venta = fila.DataBoundItem as VentaCreditoDTO;
                if (venta != null && venta.IdVenta == idVenta)
                {
                    dataGridView1.CurrentCell = fila.Cells[0];
                    fila.Selected = true;
                    return;
                }
            }
        }

        private VentaCreditoDTO ventaSeleccionada()
        {
            if (dataGridView1.CurrentRow == null) return null;
            return dataGridView1.CurrentRow.DataBoundItem as VentaCreditoDTO;
        }

        private void mostrarDetalle()
        {
            var venta = ventaSeleccionada();
            if (venta == null)
            {
                limpiar();
                btnAbonar.Enabled = false;
                btnCobrar.Enabled = false;
                btnVerAbonos.Enabled = false;
                return;
            }

            txtnoventa.Text = venta.IdVenta.ToString();
            txtconcepto.Text = venta.Concepto;
            txtfecha.Text = formatearFecha(venta.Fecha);
            txtestado.Text = venta.Estado;
            txttotal.Text = string.Format("Q {0:N2}", venta.Total);
            txtabonado.Text = string.Format("Q {0:N2}", venta.Abonado);
            txtsaldo.Text = string.Format("Q {0:N2}", venta.Saldo);
            mostrarDias(venta);

            btnAbonar.Enabled = !venta.Cobrada;
            btnCobrar.Enabled = !venta.Cobrada;
            btnVerAbonos.Enabled = true;
        }

        private void mostrarDias(VentaCreditoDTO venta)
        {
            int? dias = venta.DiasPendiente;
            if (!dias.HasValue)
            {
                txtdias.Text = "-";
                txtdias.ForeColor = ColorNormal;
                return;
            }

            txtdias.Text = dias.Value + (dias.Value == 1 ? " dia" : " dias");
            if (dias.Value > DiasCritico)
                txtdias.ForeColor = ColorCritico;
            else if (dias.Value > DiasAtencion)
                txtdias.ForeColor = ColorAtencion;
            else
                txtdias.ForeColor = ColorNormal;
        }

        private static string formatearFecha(DateTime? fecha)
        {
            return fecha.HasValue ? fecha.Value.ToString("dd/MM/yyyy") : string.Empty;
        }

        private void actualizarResumen(List<VentaCreditoDTO> lista)
        {
            var pendientes = lista.Where(v => !v.Cobrada).ToList();
            decimal saldoPendiente = pendientes.Sum(v => v.Saldo);
            decimal saldoCritico = pendientes.Where(v => v.DiasPendiente > DiasCritico).Sum(v => v.Saldo);

            lblpendientes.Text = pendientes.Count.ToString();
            lblsaldopendiente.Text = string.Format("Q {0:N2}", saldoPendiente);
            lblsaldovencido.Text = string.Format("Q {0:N2}", saldoCritico);
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            mostrarDetalle();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var venta = dataGridView1.Rows[e.RowIndex].DataBoundItem as VentaCreditoDTO;
            if (venta == null) return;

            if (venta.Cobrada)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
            else if (venta.DiasPendiente > DiasCritico)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 224, 224);
            }
            else if (venta.DiasPendiente > DiasAtencion)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 205);
            }
        }

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columna = dataGridView1.Columns[e.ColumnIndex].Name;
            ordenAscendente = columna != columnaOrden || !ordenAscendente;
            columnaOrden = columna;

            aplicarFiltro(null);

            foreach (DataGridViewColumn c in dataGridView1.Columns)
            {
                c.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            dataGridView1.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection =
                ordenAscendente ? SortOrder.Ascending : SortOrder.Descending;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                abonar();
            }
        }

        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            aplicarFiltro(null);
        }

        private void chkcobradas_CheckedChanged(object sender, EventArgs e)
        {
            dtpdesde.Enabled = chkcobradas.Checked;
            dtphasta.Enabled = chkcobradas.Checked;
            cargarVentas(null);
        }

        private void dtp_ValueChanged(object sender, EventArgs e)
        {
            if (cargando || !chkcobradas.Checked) return;
            cargarVentas(null);
        }

        private void btnAbonar_Click(object sender, EventArgs e)
        {
            abonar();
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            cobrar();
        }

        private void btnVerAbonos_Click(object sender, EventArgs e)
        {
            verAbonos();
        }

        private void abonar()
        {
            var venta = ventaSeleccionada();
            if (venta == null) return;

            if (venta.Cobrada)
            {
                MessageBox.Show(this, "La venta ya fue cobrada", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // El saldo se vuelve a leer de la BD por si otro usuario abonó mientras tanto
            decimal saldo = Bs_Venta.getsaldoventacredito(venta.IdVenta);
            if (saldo <= 0)
            {
                MessageBox.Show(this, "La venta no tiene saldo pendiente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarVentas(venta.IdVenta);
                return;
            }

            using (var frm = new frmAbonoVentaCredito(venta.IdVenta, venta.Concepto, saldo))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    cargarVentas(venta.IdVenta);
                }
            }
        }

        private void cobrar()
        {
            var venta = ventaSeleccionada();
            if (venta == null) return;

            if (venta.Cobrada)
            {
                MessageBox.Show(this, "La venta ya fue cobrada", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal saldo = Bs_Venta.getsaldoventacredito(venta.IdVenta);
            if (saldo <= 0)
            {
                MessageBox.Show(this, "La venta no tiene saldo pendiente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarVentas(venta.IdVenta);
                return;
            }

            if (MessageBox.Show(this, string.Format("¿Ya cobró el saldo de Q {0:N2} de esta venta?", saldo), "Cobrar venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (Bs_Venta.cobrarventacredito(venta.IdVenta))
            {
                MessageBox.Show(this, "Se guardó correctamente", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarVentas(venta.IdVenta);
            }
            else
            {
                MessageBox.Show(this, "No se pudo cobrar la venta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void verAbonos()
        {
            var venta = ventaSeleccionada();
            if (venta == null) return;

            using (var abonos = new frmVerAbonosVentaCredito(venta.IdVenta, venta.Concepto))
            {
                abonos.ShowDialog(this);
            }
        }

        private void frmVentasCredito_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                abonar();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F3)
            {
                verAbonos();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F4)
            {
                cobrar();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape && txtbuscar.Focused && txtbuscar.Text.Length > 0)
            {
                txtbuscar.Clear();
                e.Handled = true;
            }
        }

        private void limpiar()
        {
            txtnoventa.Clear();
            txtconcepto.Clear();
            txtfecha.Clear();
            txtestado.Clear();
            txtdias.Clear();
            txttotal.Clear();
            txtabonado.Clear();
            txtsaldo.Clear();
        }
    }
}
