namespace Deposito
{
    partial class frmPrestamosToneles
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTotal = new System.Windows.Forms.Label();
            this.nudTotal = new System.Windows.Forms.NumericUpDown();
            this.btnGuardarTotal = new System.Windows.Forms.Button();
            this.lblPrestados = new System.Windows.Forms.Label();
            this.lblDisponibles = new System.Windows.Forms.Label();
            this.lblFiltro = new System.Windows.Forms.Label();
            this.cmbFiltro = new System.Windows.Forms.ComboBox();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.btnRecogido = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            this.SuspendLayout();
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(16, 20);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(128, 17);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total de toneles:";
            //
            // nudTotal
            //
            this.nudTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.nudTotal.Location = new System.Drawing.Point(150, 17);
            this.nudTotal.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudTotal.Name = "nudTotal";
            this.nudTotal.Size = new System.Drawing.Size(90, 23);
            this.nudTotal.TabIndex = 1;
            //
            // btnGuardarTotal
            //
            this.btnGuardarTotal.Location = new System.Drawing.Point(250, 15);
            this.btnGuardarTotal.Name = "btnGuardarTotal";
            this.btnGuardarTotal.Size = new System.Drawing.Size(110, 27);
            this.btnGuardarTotal.TabIndex = 2;
            this.btnGuardarTotal.Text = "Guardar total";
            this.btnGuardarTotal.UseVisualStyleBackColor = true;
            this.btnGuardarTotal.Click += new System.EventHandler(this.btnGuardarTotal_Click);
            //
            // lblPrestados
            //
            this.lblPrestados.AutoSize = true;
            this.lblPrestados.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrestados.Location = new System.Drawing.Point(400, 20);
            this.lblPrestados.Name = "lblPrestados";
            this.lblPrestados.Size = new System.Drawing.Size(86, 17);
            this.lblPrestados.TabIndex = 3;
            this.lblPrestados.Text = "Prestados: 0";
            //
            // lblDisponibles
            //
            this.lblDisponibles.AutoSize = true;
            this.lblDisponibles.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisponibles.Location = new System.Drawing.Point(550, 20);
            this.lblDisponibles.Name = "lblDisponibles";
            this.lblDisponibles.Size = new System.Drawing.Size(101, 17);
            this.lblDisponibles.TabIndex = 4;
            this.lblDisponibles.Text = "Disponibles: 0";
            //
            // lblFiltro
            //
            this.lblFiltro.AutoSize = true;
            this.lblFiltro.Location = new System.Drawing.Point(16, 63);
            this.lblFiltro.Name = "lblFiltro";
            this.lblFiltro.Size = new System.Drawing.Size(32, 13);
            this.lblFiltro.TabIndex = 5;
            this.lblFiltro.Text = "Ver:";
            //
            // cmbFiltro
            //
            this.cmbFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltro.FormattingEnabled = true;
            this.cmbFiltro.Items.AddRange(new object[] {
            "Pendientes de recoger",
            "Recogidos",
            "Todos"});
            this.cmbFiltro.Location = new System.Drawing.Point(54, 59);
            this.cmbFiltro.Name = "cmbFiltro";
            this.cmbFiltro.Size = new System.Drawing.Size(186, 21);
            this.cmbFiltro.TabIndex = 6;
            this.cmbFiltro.SelectedIndexChanged += new System.EventHandler(this.cmbFiltro_SelectedIndexChanged);
            //
            // dgvPrestamos
            //
            this.dgvPrestamos.AllowUserToAddRows = false;
            this.dgvPrestamos.AllowUserToDeleteRows = false;
            this.dgvPrestamos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPrestamos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrestamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamos.Location = new System.Drawing.Point(16, 90);
            this.dgvPrestamos.MultiSelect = false;
            this.dgvPrestamos.Name = "dgvPrestamos";
            this.dgvPrestamos.ReadOnly = true;
            this.dgvPrestamos.RowHeadersVisible = false;
            this.dgvPrestamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamos.Size = new System.Drawing.Size(768, 360);
            this.dgvPrestamos.TabIndex = 7;
            this.dgvPrestamos.SelectionChanged += new System.EventHandler(this.dgvPrestamos_SelectionChanged);
            //
            // btnRecogido
            //
            this.btnRecogido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRecogido.Location = new System.Drawing.Point(16, 462);
            this.btnRecogido.Name = "btnRecogido";
            this.btnRecogido.Size = new System.Drawing.Size(170, 30);
            this.btnRecogido.TabIndex = 8;
            this.btnRecogido.Text = "Marcar como recogido";
            this.btnRecogido.UseVisualStyleBackColor = true;
            this.btnRecogido.Click += new System.EventHandler(this.btnRecogido_Click);
            //
            // btnSalir
            //
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.Location = new System.Drawing.Point(674, 462);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(110, 30);
            this.btnSalir.TabIndex = 9;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            //
            // frmPrestamosToneles
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 505);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnRecogido);
            this.Controls.Add(this.dgvPrestamos);
            this.Controls.Add(this.cmbFiltro);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.lblDisponibles);
            this.Controls.Add(this.lblPrestados);
            this.Controls.Add(this.btnGuardarTotal);
            this.Controls.Add(this.nudTotal);
            this.Controls.Add(this.lblTotal);
            this.Name = "frmPrestamosToneles";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Préstamo de toneles";
            this.Load += new System.EventHandler(this.frmPrestamosToneles_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudTotal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.NumericUpDown nudTotal;
        private System.Windows.Forms.Button btnGuardarTotal;
        private System.Windows.Forms.Label lblPrestados;
        private System.Windows.Forms.Label lblDisponibles;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.ComboBox cmbFiltro;
        private System.Windows.Forms.DataGridView dgvPrestamos;
        private System.Windows.Forms.Button btnRecogido;
        private System.Windows.Forms.Button btnSalir;
    }
}
