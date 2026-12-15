namespace Deposito
{
    partial class frmVerCotizaciones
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

        private void InitializeComponent()
        {
            this.lblfiltro = new System.Windows.Forms.Label();
            this.txtfiltro = new System.Windows.Forms.TextBox();
            this.lbldesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblhasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnfiltrar = new System.Windows.Forms.Button();
            this.dgvCotizaciones = new System.Windows.Forms.DataGridView();
            this.dgvDetalles = new System.Windows.Forms.DataGridView();
            this.lbltotal = new System.Windows.Forms.Label();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.btnreimprimir = new System.Windows.Forms.Button();
            this.btneliminar = new System.Windows.Forms.Button();
            this.btnsalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCotizaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).BeginInit();
            this.SuspendLayout();
            // lblfiltro
            this.lblfiltro.AutoSize = true;
            this.lblfiltro.Location = new System.Drawing.Point(12, 15);
            this.lblfiltro.Name = "lblfiltro";
            this.lblfiltro.Text = "Cliente:";
            // txtfiltro
            this.txtfiltro.Location = new System.Drawing.Point(65, 12);
            this.txtfiltro.Name = "txtfiltro";
            this.txtfiltro.Size = new System.Drawing.Size(220, 20);
            this.txtfiltro.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtfiltro_KeyDown);
            // lbldesde
            this.lbldesde.AutoSize = true;
            this.lbldesde.Location = new System.Drawing.Point(300, 15);
            this.lbldesde.Name = "lbldesde";
            this.lbldesde.Text = "Desde:";
            // dtpDesde
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(345, 12);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(100, 20);
            // lblhasta
            this.lblhasta.AutoSize = true;
            this.lblhasta.Location = new System.Drawing.Point(460, 15);
            this.lblhasta.Name = "lblhasta";
            this.lblhasta.Text = "Hasta:";
            // dtpHasta
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(502, 12);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(100, 20);
            // btnfiltrar
            this.btnfiltrar.Location = new System.Drawing.Point(615, 10);
            this.btnfiltrar.Name = "btnfiltrar";
            this.btnfiltrar.Size = new System.Drawing.Size(80, 24);
            this.btnfiltrar.Text = "Buscar";
            this.btnfiltrar.UseVisualStyleBackColor = true;
            this.btnfiltrar.Click += new System.EventHandler(this.btnfiltrar_Click);
            // dgvCotizaciones
            this.dgvCotizaciones.AllowUserToAddRows = false;
            this.dgvCotizaciones.AllowUserToDeleteRows = false;
            this.dgvCotizaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCotizaciones.Location = new System.Drawing.Point(12, 45);
            this.dgvCotizaciones.MultiSelect = false;
            this.dgvCotizaciones.Name = "dgvCotizaciones";
            this.dgvCotizaciones.ReadOnly = true;
            this.dgvCotizaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCotizaciones.Size = new System.Drawing.Size(683, 440);
            this.dgvCotizaciones.SelectionChanged += new System.EventHandler(this.dgvCotizaciones_SelectionChanged);
            // dgvDetalles
            this.dgvDetalles.AllowUserToAddRows = false;
            this.dgvDetalles.AllowUserToDeleteRows = false;
            this.dgvDetalles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalles.Location = new System.Drawing.Point(710, 45);
            this.dgvDetalles.Name = "dgvDetalles";
            this.dgvDetalles.ReadOnly = true;
            this.dgvDetalles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalles.Size = new System.Drawing.Size(560, 440);
            // lbltotal
            this.lbltotal.AutoSize = true;
            this.lbltotal.Location = new System.Drawing.Point(710, 505);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Text = "Total:";
            // txttotal
            this.txttotal.Location = new System.Drawing.Point(750, 502);
            this.txttotal.Name = "txttotal";
            this.txttotal.ReadOnly = true;
            this.txttotal.Size = new System.Drawing.Size(120, 20);
            // btnreimprimir
            this.btnreimprimir.Location = new System.Drawing.Point(12, 495);
            this.btnreimprimir.Name = "btnreimprimir";
            this.btnreimprimir.Size = new System.Drawing.Size(120, 32);
            this.btnreimprimir.Text = "Reimprimir";
            this.btnreimprimir.UseVisualStyleBackColor = true;
            this.btnreimprimir.Click += new System.EventHandler(this.btnreimprimir_Click);
            // btneliminar
            this.btneliminar.Location = new System.Drawing.Point(140, 495);
            this.btneliminar.Name = "btneliminar";
            this.btneliminar.Size = new System.Drawing.Size(120, 32);
            this.btneliminar.Text = "Eliminar";
            this.btneliminar.UseVisualStyleBackColor = true;
            this.btneliminar.Click += new System.EventHandler(this.btneliminar_Click);
            // btnsalir
            this.btnsalir.Location = new System.Drawing.Point(268, 495);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(120, 32);
            this.btnsalir.Text = "Salir";
            this.btnsalir.UseVisualStyleBackColor = true;
            this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
            // frmVerCotizaciones
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 540);
            this.Controls.Add(this.lblfiltro);
            this.Controls.Add(this.txtfiltro);
            this.Controls.Add(this.lbldesde);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblhasta);
            this.Controls.Add(this.dtpHasta);
            this.Controls.Add(this.btnfiltrar);
            this.Controls.Add(this.dgvCotizaciones);
            this.Controls.Add(this.dgvDetalles);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.btnreimprimir);
            this.Controls.Add(this.btneliminar);
            this.Controls.Add(this.btnsalir);
            this.Name = "frmVerCotizaciones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ver cotizaciones";
            this.Load += new System.EventHandler(this.frmVerCotizaciones_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCotizaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblfiltro;
        private System.Windows.Forms.TextBox txtfiltro;
        private System.Windows.Forms.Label lbldesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblhasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnfiltrar;
        private System.Windows.Forms.DataGridView dgvCotizaciones;
        private System.Windows.Forms.DataGridView dgvDetalles;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.Button btnreimprimir;
        private System.Windows.Forms.Button btneliminar;
        private System.Windows.Forms.Button btnsalir;
    }
}
