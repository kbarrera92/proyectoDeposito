using System;
using System.Data;
using System.Windows.Forms;
using Negocio;

namespace Deposito
{
    public partial class frmCotizacion : Form
    {
        private decimal costo;

        DataSet ds = new dsReportes();
        public frmCotizacion()
        {
            InitializeComponent();
        }

        private void frmCotizacion_Load(object sender, EventArgs e)
        {
            Bs_Producto.llenardgv(dataGridView1);
            if (!Bs_Usuario.isAdmin) dataGridView1.Columns["Costo"].Visible = false;
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btndescartar_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Debe seleccionar un detalle para eliminarlo", "Seleccione un detalle", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show(this, "Desea eliminar este detalle?", "Eliminando", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dataGridView2.Rows.RemoveAt(dataGridView2.CurrentRow.Index);
                    txttotal.Text = string.Format("{0:N2}", calculartotal());
                }
            }
        }

        private double calculartotal()
        {
            double total = 0.00d;

            foreach (DataGridViewRow fila in dataGridView2.Rows)
            {
                total += double.Parse(fila.Cells[4].Value.ToString());
            }

            return total;
        }

        private void limpiardatos()
        {
            txtcodpro.Clear();
            txtdesc.Clear();
            txtexistencia.Text = "0";
            txtprecio.Text = "0.00";
            txtcantidad.Text = "0";
            txtsubtotal.Text = "0.00";
            txtdetsabores.Clear();
            txtbuscar.Clear();
            txtbuscar.Select();
            costo = 0m;
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            decimal cantidad;
            if (!decimal.TryParse(txtcantidad.Text, out cantidad) || cantidad <= 0 || txtprecio.Text.Trim().Equals("") || txtcodpro.Text.Trim().Equals(""))
            {
                MessageBox.Show(this, "Seleccione un producto e ingrese precio y cantidad validos", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // La cotizacion no toca el stock: solo se avisa si no hay existencia suficiente.
            decimal existencia;
            if (decimal.TryParse(txtexistencia.Text, out existencia) && existencia < cantidad)
            {
                if (MessageBox.Show(this, "La existencia actual (" + existencia + ") es menor a la cantidad cotizada. ¿Agregar de todos modos?", "Existencia insuficiente", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
            }

            dataGridView2.Rows.Add(txtcodpro.Text, txtdesc.Text, txtcantidad.Text, string.Format("{0:N2}", decimal.Parse(txtprecio.Text)), txtsubtotal.Text, txtdetsabores.Text, costo);
            txttotal.Text = string.Format("{0:N2}", calculartotal());
            limpiardatos();
        }

        private void btnregistrar_Click(object sender, EventArgs e)
        {
            agregarcotizacion();
        }


        private void agregarcotizacion()
        {
            if (txtcliente.Text.Trim().Length == 0)
            {
                MessageBox.Show(this, "Ingrese el nombre del cliente", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtcliente.Select();
                return;
            }

            if (dataGridView2.Rows.Count == 0)
            {
                MessageBox.Show(this, "No hay ningun detalle en esta cotizacion", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            Entidad.COTIZACION cotizacion = new Entidad.COTIZACION()
            {
                FECHA = dateTimePicker1.Value,
                CLIENTE = txtcliente.Text.Trim(),
                USUARIO = Bs_Usuario.usuarioActual,
                TOTAL = decimal.Parse(txttotal.Text),
                OBSERVACIONES = txtobservaciones.Text.Trim().Length == 0 ? null : txtobservaciones.Text.Trim()
            };

            long id;
            try
            {
                id = Bs_Cotizacion.registrarCotizacion(cotizacion, construirDetalles());
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Hubo un error al registrar la cotizacion: " + ex.Message, "Algo salio mal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            llenarDT();
            try
            {
                rptCotizacion informe = new rptCotizacion();
                informe.SetDataSource(ds.Tables["dtPedido"]);
                informe.SetParameterValue("npedido", id);
                informe.SetParameterValue("fecha", dateTimePicker1.Value.Date);
                informe.SetParameterValue("cliente", cotizacion.CLIENTE);
                frmVerReportes reporte = new frmVerReportes();
                reporte.crystalReportViewer1.ReportSource = informe;
                reporte.Show();
            }
            catch (Exception)
            {
                MessageBox.Show(this, "La cotizacion " + id + " se guardo, pero hubo un error al generar el reporte", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            txttotal.Clear();
            dataGridView2.Rows.Clear();
            txtcliente.Clear();
            txtobservaciones.Clear();
            limpiardatos();
        }

        //Reporte
        private void llenarDT()
        {
            ds = new dsReportes();

            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                var detalle = dataGridView2.Rows[i].Cells[5].Value.ToString();
                var descripcion = dataGridView2.Rows[i].Cells[1].Value.ToString() + (detalle.Length > 0 ? "(" + detalle + ")" : "");
                DataRow dr = ds.Tables["dtPedido"].NewRow();
                dr["ID"] = i + 1;
                dr["DESCRIPCION"] = descripcion;
                dr["CANTIDAD"] = dataGridView2.Rows[i].Cells[2].Value;
                dr["PRECIO"] = dataGridView2.Rows[i].Cells[3].Value;
                dr["SUBTOTAL"] = dataGridView2.Rows[i].Cells[4].Value.ToString();
                ds.Tables["dtPedido"].Rows.Add(dr);
            }
        }

        private System.Collections.Generic.List<Entidad.COTIZACIONDETA> construirDetalles()
        {
            var detalles = new System.Collections.Generic.List<Entidad.COTIZACIONDETA>();

            foreach (DataGridViewRow fila in dataGridView2.Rows)
            {
                detalles.Add(new Entidad.COTIZACIONDETA()
                {
                    IDPRODUCTO = int.Parse(fila.Cells[0].Value.ToString()),
                    DESCRIPCION = fila.Cells[1].Value.ToString(),
                    CANTIDAD = decimal.Parse(fila.Cells[2].Value.ToString()),
                    PRECIO = decimal.Parse(fila.Cells[3].Value.ToString()),
                    SUBTOTAL = decimal.Parse(fila.Cells[4].Value.ToString()),
                    DETALLESAB = fila.Cells[5].Value.ToString()
                });
            }

            return detalles;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtcodpro.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtdesc.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            costo = Convert.ToDecimal(dataGridView1.CurrentRow.Cells[2].Value.ToString());
            txtprecio.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtexistencia.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
        }

        private void txtprecio_TextChanged(object sender, EventArgs e)
        {
            if (txtprecio.Text.Trim().Equals(""))
            {
                txtsubtotal.Text = "0.00";
            }
            else
            {
                txtsubtotal.Text = string.Format("{0}", double.Parse(txtprecio.Text) * double.Parse(txtcantidad.Text));
            }
        }

        private void txtcantidad_TextChanged(object sender, EventArgs e)
        {
            if (txtcantidad.Text.Equals(""))
            {
                txtsubtotal.Text = "0.00";
            }
            else if (!decimal.TryParse(txtcantidad.Text, out decimal decValue))
            {
                return;
            }
            else
            {
                txtsubtotal.Text = string.Format("{0:N2}", double.Parse(txtprecio.Text) * double.Parse(txtcantidad.Text));
            }
        }

        private void txtprecio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                txtcantidad.Select();
            }
        }

        private void txtcantidad_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (decimal.Parse(txtcantidad.Text) <= 0)
                    {
                        MessageBox.Show("Cantidad invalida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!decimal.TryParse(txtcantidad.Text, out decimal decValue))
                    {
                        MessageBox.Show("Cantidad invalida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    txtdetsabores.Select();
                }
            }
            catch 
            {
                throw;
            }
        }

        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            Bs_Producto.filtrardgv(dataGridView1, txtbuscar.Text.Trim());
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnagregar.PerformClick();
            }
        }

        private void frmCotizacion_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.F7)
            {
                btnregistrar.PerformClick();
            }
        }

        private void txtbuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    dataGridView1.CurrentCell = dataGridView1.Rows[0].Cells[0];
                    dataGridView1.Focus();
                }
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtcodpro.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                txtdesc.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                costo = Convert.ToDecimal(dataGridView1.CurrentRow.Cells[2].Value.ToString());
                txtprecio.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                txtexistencia.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
                txtprecio.Select();
            }

        }
    }
}
