using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Negocio;
using System.Drawing.Printing;

namespace Deposito
{
    public partial class frmVerPedidos : Form
    {
        DataSet ds = new dsReportes();
        public frmVerPedidos()
        {
            InitializeComponent();
        }

        //Reporte
        private void llenarDT()
        {
            ds = new dsReportes();
            DataTable dt;
            string detalles;
            dt = ds.Tables["dtPedido"];
            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                detalles = dataGridView2.Rows[i].Cells[6].Value == null ? "" : dataGridView2.Rows[i].Cells[6].Value.ToString();
                var descripcion = dataGridView2.Rows[i].Cells[2].Value.ToString() + "("
                    + detalles + ")";
                DataRow drdesxcli = ds.Tables["dtPedido"].NewRow();
                drdesxcli["ID"] = i + 1;
                drdesxcli["DESCRIPCION"] = descripcion;
                drdesxcli["CANTIDAD"] = dataGridView2.Rows[i].Cells[3].Value;
                drdesxcli["PRECIO"] = dataGridView2.Rows[i].Cells[4].Value;
                drdesxcli["SUBTOTAL"] = dataGridView2.Rows[i].Cells[5].Value.ToString();

                ds.Tables["dtPedido"].Rows.Add(drdesxcli);
            }
        }
        
        private void frmVerPedidos_Load(object sender, EventArgs e)
        {

            Bs_Pedido.llenardgv(dataGridView1);
            dataGridView1.Columns[4].Visible = false;
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.Columns[0].DataPropertyName = "ID";
            dataGridView2.Columns[1].DataPropertyName = "IDPRODUCTO";
            dataGridView2.Columns[2].DataPropertyName = "DESCRIPCION";
            dataGridView2.Columns[3].DataPropertyName = "CANTIDAD";
            dataGridView2.Columns[4].DataPropertyName = "PRECIO";
            dataGridView2.Columns[5].DataPropertyName = "SUBTOTAL";
            dataGridView2.Columns[6].DataPropertyName = "DETALLESAB";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtnpedido.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtfechapedido.Text = String.Format("{0:dd/MM/yyyy}", dataGridView1.CurrentRow.Cells[1].Value);
            txtnombrecliente.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            lblidcliente.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();

            Bs_Pedido.llenardgvdetalles(dataGridView2, int.Parse(txtnpedido.Text));
            txttotalpedido.Text = string.Format("{0:N2}", calculartotal());
        }

        private double calculartotal()
        {
            double total = 0.00d;

            foreach (DataGridViewRow fila in dataGridView2.Rows)
            {
                total += double.Parse(fila.Cells[5].Value.ToString());
            }

            return total;
        }

        private void dataGridView2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                dataGridView1.CurrentRow.Cells[5].Value = string.Format("{0:N2}", (double.Parse(dataGridView1.CurrentRow.Cells[3].Value.ToString()) * double.Parse(dataGridView1.CurrentRow.Cells[4].Value.ToString())));
                txttotalpedido.Text = string.Format("{0:N2}", calculartotal());
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btneliminarpedido_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnpedido.Text))
            {
                MessageBox.Show(this, "Seleccione un pedido", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int npedido = int.Parse(txtnpedido.Text);
            if (Bs_Tonel.tienePrestamos(npedido))
            {
                MessageBox.Show("El pedido tiene toneles prestados, no se puede eliminar", "Hubo un error al eliminar el pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (Bs_Pedido.Validapedidocuadrado(npedido))
            {
                MessageBox.Show("El pedido no se puede eliminar, ya fue cuadrado", "Hubo un error al eliminar el pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, "Desea eliminar este pedido?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Bs_Pedido.eliminarPedido(npedido))
                {
                    MessageBox.Show(this, "Se eliminó el pedido", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView2.DataSource = null;
                    txttotalpedido.Clear();
                    Bs_Pedido.llenardgv(dataGridView1);
                    dataGridView1.Columns[4].Visible = false;
                    txtnpedido.Clear();
                    txtnombrecliente.Clear();
                    txtfechapedido.Clear();

                    frmPrincipal frmpadre = MdiParent as frmPrincipal;

                    if (frmpadre != null)
                    {
                        int bajoStock = Bs_Producto.ConsultaProductosConBajoStock();
                        frmpadre.toolStripButton5.Text = $"Bajo Stock: {bajoStock:0}";
                        frmpadre.toolStripButton5.BackColor = bajoStock > 0 ? Color.Salmon : Color.Transparent;
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmProductos producto = new frmProductos();
            producto.Show();
        }

        

        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {

            Bs_Pedido.filtrardgv(dataGridView1, txtbuscar.Text.Trim());
            dataGridView1.Columns[4].Visible = false;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            llenarDT();
            //imprimirComprobante();
            try
            {
                rptPedidos informe = new rptPedidos();
                informe.SetDataSource(ds.Tables["dtPedido"]);
                informe.SetParameterValue("npedido", int.Parse(txtnpedido.Text.Trim()));
                informe.SetParameterValue("fecha", DateTime.Parse(txtfechapedido.Text));
                informe.SetParameterValue("cliente", txtnombrecliente.Text);
                informe.SetParameterValue("saldo", Bs_Cliente.obtenerSaldoAnterior(int.Parse(lblidcliente.Text)));
                frmVerReportes reporte = new frmVerReportes();
                reporte.crystalReportViewer1.ReportSource = informe;
                //MessageBox.Show(ds.Tables["dtreporteviajes"].Rows.Count.ToString());
                reporte.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el reporte", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font f1 = new Font("Constantia", 15, FontStyle.Bold, GraphicsUnit.Point);
            Font f2 = new Font("Constantia", 14, FontStyle.Bold, GraphicsUnit.Point);
            Font f3 = new Font("Constantia", 12, FontStyle.Regular, GraphicsUnit.Point);
            Pen pen = new System.Drawing.Pen(Brushes.Black, 2);

            e.Graphics.DrawString("Pedido No _____" + txtnpedido.Text + "______", f1, Brushes.Black, new PointF(50, 15));
            e.Graphics.DrawString("Fecha: " + txtfechapedido.Text, f1, Brushes.Black, new PointF(320, 15));
            e.Graphics.DrawString("Deposito Nohemí", f1, Brushes.Black, new PointF(50, 40));
            e.Graphics.DrawString("Teléfono: 3121-8864", f1, Brushes.Black, new PointF(50, 65));
            e.Graphics.DrawString("Cliente: " + txtnombrecliente.Text, f1, Brushes.Black, new PointF(50, 90));
            e.Graphics.DrawImage(Image.FromFile("depo.jpg"), 635, 15, 150, 100);
            e.Graphics.DrawLine(pen, new Point(50, 125), new Point(780, 125));

            e.Graphics.DrawString("No.", f2, Brushes.Blue, new PointF(55, 135));
            e.Graphics.DrawString("Descripción", f2, Brushes.Blue, new PointF(130, 135));
            e.Graphics.DrawString("Cantidad", f2, Brushes.Blue, new PointF(420, 135));
            e.Graphics.DrawString("Precio", f2, Brushes.Blue, new PointF(540, 135));
            e.Graphics.DrawString("Subtotal", f2, Brushes.Blue, new PointF(660, 135));

            int ini = 170;
            foreach (DataGridViewRow fila in dataGridView2.Rows)
            {
                e.Graphics.DrawString(fila.Cells[0].Value.ToString(), f3, Brushes.Black, new PointF(55, ini));
                e.Graphics.DrawString(fila.Cells[2].Value.ToString(), f3, Brushes.Black, new PointF(130, ini));
                e.Graphics.DrawString(fila.Cells[3].Value.ToString(), f3, Brushes.Black, new PointF(420, ini));
                e.Graphics.DrawString(fila.Cells[4].Value.ToString(), f3, Brushes.Black, new PointF(540, ini));
                e.Graphics.DrawString(fila.Cells[5].Value.ToString(), f3, Brushes.Black, new PointF(660, ini));

                ini += 20;
            }

            e.Graphics.DrawString("Total: " + txttotalpedido.Text, f1, Brushes.Blue, new PointF(580, 450));
        }

        private void buttonBorrar_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null && int.Parse(dataGridView2.CurrentRow.Cells[1].Value.ToString()) == Bs_Tonel.PRODUCTO_TONEL)
            {
                MessageBox.Show(this, "Los toneles prestados se gestionan desde Préstamo de toneles", "Toneles", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int npedido = int.Parse(txtnpedido.Text);
            int det = int.Parse(dataGridView2.CurrentRow.Cells[0].Value.ToString());
            if (MessageBox.Show(this, "Desea eliminar este detalle del pedido?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Bs_Pedido.eliminarDetalle(det, npedido))
                {
                    MessageBox.Show("Se eliminó correctamente el detalle del pedido", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Bs_Pedido.llenardgvdetalles(dataGridView2, npedido);
                    txttotalpedido.Text = string.Format("{0:N2}", calculartotal());
                }

                Bs_Pedido.llenardgv(dataGridView1);
            }

            frmPrincipal frmpadre = MdiParent as frmPrincipal;

            if (frmpadre != null)
            {
                frmpadre.toolStripButton5.Text =
                    $"Bajo Stock: {Bs_Producto.ConsultaProductosConBajoStock():0}";
                frmpadre.toolStripButton5.BackColor = (Bs_Producto.ConsultaProductosConBajoStock() > 0) ? Color.Salmon : Color.Transparent;
            }
        }
    }
}
