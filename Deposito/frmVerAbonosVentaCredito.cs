using Negocio;
using System;
using System.Windows.Forms;

namespace Deposito
{
    public partial class frmVerAbonosVentaCredito : Form
    {
        private readonly int idVenta;

        public frmVerAbonosVentaCredito()
        {
            InitializeComponent();
        }

        public frmVerAbonosVentaCredito(int idVenta, string concepto) : this()
        {
            this.idVenta = idVenta;
            this.Text = "Abonos de la venta " + idVenta + " - " + concepto;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void frmVerAbonosVentaCredito_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            agregarColumna("Id", "No.", 15, null, DataGridViewContentAlignment.MiddleCenter);
            agregarColumna("Fecha", "Fecha", 25, "dd/MM/yyyy", DataGridViewContentAlignment.MiddleCenter);
            agregarColumna("Importe", "Importe", 25, "N2", DataGridViewContentAlignment.MiddleRight);
            agregarColumna("Usuario", "Usuario", 35, null, DataGridViewContentAlignment.MiddleLeft);

            var abonos = Bs_Venta.obtenerabonosventacredito(idVenta);
            dataGridView1.DataSource = abonos;

            if (abonos.Count == 0)
            {
                label1.Text = "LISTADO DE ABONOS (ESTA VENTA NO TIENE ABONOS)";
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

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
