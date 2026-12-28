namespace Deposito
{
    partial class frmVentasCredito
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlbusqueda = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbuscar = new System.Windows.Forms.TextBox();
            this.chkcobradas = new System.Windows.Forms.CheckBox();
            this.lbldesde = new System.Windows.Forms.Label();
            this.dtpdesde = new System.Windows.Forms.DateTimePicker();
            this.lblhasta = new System.Windows.Forms.Label();
            this.dtphasta = new System.Windows.Forms.DateTimePicker();
            this.pnlpendientes = new System.Windows.Forms.Panel();
            this.lblpendientes = new System.Windows.Forms.Label();
            this.lblcappendientes = new System.Windows.Forms.Label();
            this.pnlsaldopendiente = new System.Windows.Forms.Panel();
            this.lblsaldopendiente = new System.Windows.Forms.Label();
            this.lblcapsaldopendiente = new System.Windows.Forms.Label();
            this.pnlsaldovencido = new System.Windows.Forms.Panel();
            this.lblsaldovencido = new System.Windows.Forms.Label();
            this.lblcapsaldovencido = new System.Windows.Forms.Label();
            this.lbldetalle = new System.Windows.Forms.Label();
            this.lblcapnoventa = new System.Windows.Forms.Label();
            this.txtnoventa = new System.Windows.Forms.TextBox();
            this.lblcapconcepto = new System.Windows.Forms.Label();
            this.txtconcepto = new System.Windows.Forms.TextBox();
            this.lblcapfecha = new System.Windows.Forms.Label();
            this.txtfecha = new System.Windows.Forms.TextBox();
            this.lblcapestado = new System.Windows.Forms.Label();
            this.txtestado = new System.Windows.Forms.TextBox();
            this.lblcapdias = new System.Windows.Forms.Label();
            this.txtdias = new System.Windows.Forms.TextBox();
            this.lblcaptotal = new System.Windows.Forms.Label();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.lblcapabonado = new System.Windows.Forms.Label();
            this.txtabonado = new System.Windows.Forms.TextBox();
            this.lblcapsaldo = new System.Windows.Forms.Label();
            this.txtsaldo = new System.Windows.Forms.TextBox();
            this.btnAbonar = new System.Windows.Forms.Button();
            this.btnCobrar = new System.Windows.Forms.Button();
            this.btnVerAbonos = new System.Windows.Forms.Button();
            this.pnlbusqueda.SuspendLayout();
            this.pnlpendientes.SuspendLayout();
            this.pnlsaldopendiente.SuspendLayout();
            this.pnlsaldovencido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            //
            // btnSalir
            //
            this.btnSalir.BackColor = System.Drawing.Color.White;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(111)))), ((int)(((byte)(98)))));
            this.btnSalir.FlatAppearance.BorderSize = 1;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(111)))), ((int)(((byte)(98)))));
            this.btnSalir.Image = null;
            this.btnSalir.Location = new System.Drawing.Point(881, 496);
            this.btnSalir.Size = new System.Drawing.Size(100, 28);
            this.btnSalir.TabIndex = 8;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            //
            // pnlbusqueda
            //
            this.pnlbusqueda.Controls.Add(this.chkcobradas);
            this.pnlbusqueda.Controls.Add(this.txtbuscar);
            this.pnlbusqueda.Controls.Add(this.label1);
            this.pnlbusqueda.Controls.Add(this.dtphasta);
            this.pnlbusqueda.Controls.Add(this.lblhasta);
            this.pnlbusqueda.Controls.Add(this.dtpdesde);
            this.pnlbusqueda.Controls.Add(this.lbldesde);
            this.pnlbusqueda.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlbusqueda.Location = new System.Drawing.Point(0, 0);
            this.pnlbusqueda.Name = "pnlbusqueda";
            this.pnlbusqueda.Size = new System.Drawing.Size(993, 52);
            this.pnlbusqueda.TabIndex = 0;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Buscar:";
            //
            // txtbuscar
            //
            this.txtbuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbuscar.Location = new System.Drawing.Point(62, 15);
            this.txtbuscar.Name = "txtbuscar";
            this.txtbuscar.Size = new System.Drawing.Size(280, 23);
            this.txtbuscar.TabIndex = 1;
            this.txtbuscar.TextChanged += new System.EventHandler(this.txtbuscar_TextChanged);
            //
            // chkcobradas
            //
            this.chkcobradas.AutoSize = true;
            this.chkcobradas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkcobradas.Location = new System.Drawing.Point(358, 16);
            this.chkcobradas.Name = "chkcobradas";
            this.chkcobradas.Size = new System.Drawing.Size(120, 19);
            this.chkcobradas.TabIndex = 2;
            this.chkcobradas.Text = "Mostrar cobradas";
            this.chkcobradas.UseVisualStyleBackColor = true;
            this.chkcobradas.CheckedChanged += new System.EventHandler(this.chkcobradas_CheckedChanged);
            //
            // lbldesde
            //
            this.lbldesde.AutoSize = true;
            this.lbldesde.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldesde.Location = new System.Drawing.Point(498, 18);
            this.lbldesde.Name = "lbldesde";
            this.lbldesde.Size = new System.Drawing.Size(41, 15);
            this.lbldesde.TabIndex = 3;
            this.lbldesde.Text = "Cobro desde:";
            //
            // dtpdesde
            //
            this.dtpdesde.Enabled = false;
            this.dtpdesde.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpdesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdesde.Location = new System.Drawing.Point(590, 14);
            this.dtpdesde.Name = "dtpdesde";
            this.dtpdesde.Size = new System.Drawing.Size(100, 23);
            this.dtpdesde.TabIndex = 4;
            this.dtpdesde.ValueChanged += new System.EventHandler(this.dtp_ValueChanged);
            //
            // lblhasta
            //
            this.lblhasta.AutoSize = true;
            this.lblhasta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhasta.Location = new System.Drawing.Point(702, 18);
            this.lblhasta.Name = "lblhasta";
            this.lblhasta.Size = new System.Drawing.Size(39, 15);
            this.lblhasta.TabIndex = 5;
            this.lblhasta.Text = "hasta:";
            //
            // dtphasta
            //
            this.dtphasta.Enabled = false;
            this.dtphasta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtphasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtphasta.Location = new System.Drawing.Point(745, 14);
            this.dtphasta.Name = "dtphasta";
            this.dtphasta.Size = new System.Drawing.Size(100, 23);
            this.dtphasta.TabIndex = 6;
            this.dtphasta.ValueChanged += new System.EventHandler(this.dtp_ValueChanged);
            //
            // dataGridView1
            //
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.ColumnHeadersHeight = 28;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(111)))), ((int)(((byte)(98)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dataGridView1.Location = new System.Drawing.Point(12, 60);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(969, 220);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            this.dataGridView1.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_ColumnHeaderMouseClick);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            //
            // pnlpendientes
            //
            this.pnlpendientes.Controls.Add(this.lblpendientes);
            this.pnlpendientes.Controls.Add(this.lblcappendientes);
            this.pnlpendientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlpendientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlpendientes.Location = new System.Drawing.Point(12, 290);
            this.pnlpendientes.Name = "pnlpendientes";
            this.pnlpendientes.Size = new System.Drawing.Size(315, 65);
            this.pnlpendientes.TabIndex = 2;
            //
            // lblpendientes
            //
            this.lblpendientes.AutoSize = true;
            this.lblpendientes.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.lblpendientes.Location = new System.Drawing.Point(10, 26);
            this.lblpendientes.Name = "lblpendientes";
            this.lblpendientes.Size = new System.Drawing.Size(66, 25);
            this.lblpendientes.TabIndex = 3;
            this.lblpendientes.Text = "0";
            //
            // lblcappendientes
            //
            this.lblcappendientes.AutoSize = true;
            this.lblcappendientes.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcappendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcappendientes.Location = new System.Drawing.Point(10, 8);
            this.lblcappendientes.Name = "lblcappendientes";
            this.lblcappendientes.Size = new System.Drawing.Size(105, 12);
            this.lblcappendientes.TabIndex = 2;
            this.lblcappendientes.Text = "VENTAS PENDIENTES";
            //
            // pnlsaldopendiente
            //
            this.pnlsaldopendiente.Controls.Add(this.lblsaldopendiente);
            this.pnlsaldopendiente.Controls.Add(this.lblcapsaldopendiente);
            this.pnlsaldopendiente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlsaldopendiente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlsaldopendiente.Location = new System.Drawing.Point(339, 290);
            this.pnlsaldopendiente.Name = "pnlsaldopendiente";
            this.pnlsaldopendiente.Size = new System.Drawing.Size(315, 65);
            this.pnlsaldopendiente.TabIndex = 3;
            //
            // lblsaldopendiente
            //
            this.lblsaldopendiente.AutoSize = true;
            this.lblsaldopendiente.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsaldopendiente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.lblsaldopendiente.Location = new System.Drawing.Point(10, 26);
            this.lblsaldopendiente.Name = "lblsaldopendiente";
            this.lblsaldopendiente.Size = new System.Drawing.Size(66, 25);
            this.lblsaldopendiente.TabIndex = 3;
            this.lblsaldopendiente.Text = "Q 0.00";
            //
            // lblcapsaldopendiente
            //
            this.lblcapsaldopendiente.AutoSize = true;
            this.lblcapsaldopendiente.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapsaldopendiente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapsaldopendiente.Location = new System.Drawing.Point(10, 8);
            this.lblcapsaldopendiente.Name = "lblcapsaldopendiente";
            this.lblcapsaldopendiente.Size = new System.Drawing.Size(105, 12);
            this.lblcapsaldopendiente.TabIndex = 2;
            this.lblcapsaldopendiente.Text = "SALDO PENDIENTE";
            //
            // pnlsaldovencido
            //
            this.pnlsaldovencido.Controls.Add(this.lblsaldovencido);
            this.pnlsaldovencido.Controls.Add(this.lblcapsaldovencido);
            this.pnlsaldovencido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlsaldovencido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlsaldovencido.Location = new System.Drawing.Point(666, 290);
            this.pnlsaldovencido.Name = "pnlsaldovencido";
            this.pnlsaldovencido.Size = new System.Drawing.Size(315, 65);
            this.pnlsaldovencido.TabIndex = 4;
            //
            // lblsaldovencido
            //
            this.lblsaldovencido.AutoSize = true;
            this.lblsaldovencido.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsaldovencido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblsaldovencido.Location = new System.Drawing.Point(10, 26);
            this.lblsaldovencido.Name = "lblsaldovencido";
            this.lblsaldovencido.Size = new System.Drawing.Size(66, 25);
            this.lblsaldovencido.TabIndex = 3;
            this.lblsaldovencido.Text = "Q 0.00";
            //
            // lblcapsaldovencido
            //
            this.lblcapsaldovencido.AutoSize = true;
            this.lblcapsaldovencido.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapsaldovencido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapsaldovencido.Location = new System.Drawing.Point(10, 8);
            this.lblcapsaldovencido.Name = "lblcapsaldovencido";
            this.lblcapsaldovencido.Size = new System.Drawing.Size(105, 12);
            this.lblcapsaldovencido.TabIndex = 2;
            this.lblcapsaldovencido.Text = "SALDO MAYOR A 30 DIAS";
            //
            // lbldetalle
            //
            this.lbldetalle.AutoSize = true;
            this.lbldetalle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lbldetalle.Location = new System.Drawing.Point(12, 366);
            this.lbldetalle.Name = "lbldetalle";
            this.lbldetalle.Size = new System.Drawing.Size(130, 13);
            this.lbldetalle.TabIndex = 5;
            this.lbldetalle.Text = "DETALLE DE LA VENTA";
            //
            // lblcapnoventa
            //
            this.lblcapnoventa.AutoSize = true;
            this.lblcapnoventa.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapnoventa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapnoventa.Location = new System.Drawing.Point(12, 386);
            this.lblcapnoventa.Name = "lblcapnoventa";
            this.lblcapnoventa.Size = new System.Drawing.Size(60, 12);
            this.lblcapnoventa.TabIndex = 8;
            this.lblcapnoventa.Text = "NO. VENTA";
            //
            // txtnoventa
            //
            this.txtnoventa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtnoventa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnoventa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnoventa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtnoventa.Location = new System.Drawing.Point(12, 402);
            this.txtnoventa.Name = "txtnoventa";
            this.txtnoventa.ReadOnly = true;
            this.txtnoventa.Size = new System.Drawing.Size(110, 25);
            this.txtnoventa.TabIndex = 9;
            this.txtnoventa.TabStop = false;
            //
            // lblcapconcepto
            //
            this.lblcapconcepto.AutoSize = true;
            this.lblcapconcepto.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapconcepto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapconcepto.Location = new System.Drawing.Point(134, 386);
            this.lblcapconcepto.Name = "lblcapconcepto";
            this.lblcapconcepto.Size = new System.Drawing.Size(60, 12);
            this.lblcapconcepto.TabIndex = 10;
            this.lblcapconcepto.Text = "CONCEPTO";
            //
            // txtconcepto
            //
            this.txtconcepto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtconcepto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtconcepto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtconcepto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtconcepto.Location = new System.Drawing.Point(134, 402);
            this.txtconcepto.Name = "txtconcepto";
            this.txtconcepto.ReadOnly = true;
            this.txtconcepto.Size = new System.Drawing.Size(512, 25);
            this.txtconcepto.TabIndex = 11;
            this.txtconcepto.TabStop = false;
            //
            // lblcapfecha
            //
            this.lblcapfecha.AutoSize = true;
            this.lblcapfecha.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapfecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapfecha.Location = new System.Drawing.Point(658, 386);
            this.lblcapfecha.Name = "lblcapfecha";
            this.lblcapfecha.Size = new System.Drawing.Size(35, 12);
            this.lblcapfecha.TabIndex = 12;
            this.lblcapfecha.Text = "FECHA";
            //
            // txtfecha
            //
            this.txtfecha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtfecha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtfecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtfecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtfecha.Location = new System.Drawing.Point(658, 402);
            this.txtfecha.Name = "txtfecha";
            this.txtfecha.ReadOnly = true;
            this.txtfecha.Size = new System.Drawing.Size(150, 25);
            this.txtfecha.TabIndex = 13;
            this.txtfecha.TabStop = false;
            //
            // lblcapestado
            //
            this.lblcapestado.AutoSize = true;
            this.lblcapestado.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapestado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapestado.Location = new System.Drawing.Point(820, 386);
            this.lblcapestado.Name = "lblcapestado";
            this.lblcapestado.Size = new System.Drawing.Size(45, 12);
            this.lblcapestado.TabIndex = 14;
            this.lblcapestado.Text = "ESTADO";
            //
            // txtestado
            //
            this.txtestado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtestado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtestado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtestado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtestado.Location = new System.Drawing.Point(820, 402);
            this.txtestado.Name = "txtestado";
            this.txtestado.ReadOnly = true;
            this.txtestado.Size = new System.Drawing.Size(161, 25);
            this.txtestado.TabIndex = 15;
            this.txtestado.TabStop = false;
            //
            // lblcapdias
            //
            this.lblcapdias.AutoSize = true;
            this.lblcapdias.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapdias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapdias.Location = new System.Drawing.Point(12, 438);
            this.lblcapdias.Name = "lblcapdias";
            this.lblcapdias.Size = new System.Drawing.Size(85, 12);
            this.lblcapdias.TabIndex = 16;
            this.lblcapdias.Text = "DIAS PENDIENTE";
            //
            // txtdias
            //
            this.txtdias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtdias.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdias.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtdias.Location = new System.Drawing.Point(12, 454);
            this.txtdias.Name = "txtdias";
            this.txtdias.ReadOnly = true;
            this.txtdias.Size = new System.Drawing.Size(200, 25);
            this.txtdias.TabIndex = 17;
            this.txtdias.TabStop = false;
            //
            // lblcaptotal
            //
            this.lblcaptotal.AutoSize = true;
            this.lblcaptotal.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcaptotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcaptotal.Location = new System.Drawing.Point(224, 438);
            this.lblcaptotal.Name = "lblcaptotal";
            this.lblcaptotal.Size = new System.Drawing.Size(33, 12);
            this.lblcaptotal.TabIndex = 18;
            this.lblcaptotal.Text = "TOTAL";
            //
            // txttotal
            //
            this.txttotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txttotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.txttotal.Location = new System.Drawing.Point(224, 454);
            this.txttotal.Name = "txttotal";
            this.txttotal.ReadOnly = true;
            this.txttotal.Size = new System.Drawing.Size(200, 25);
            this.txttotal.TabIndex = 19;
            this.txttotal.TabStop = false;
            this.txttotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblcapabonado
            //
            this.lblcapabonado.AutoSize = true;
            this.lblcapabonado.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapabonado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapabonado.Location = new System.Drawing.Point(436, 438);
            this.lblcapabonado.Name = "lblcapabonado";
            this.lblcapabonado.Size = new System.Drawing.Size(50, 12);
            this.lblcapabonado.TabIndex = 20;
            this.lblcapabonado.Text = "ABONADO";
            //
            // txtabonado
            //
            this.txtabonado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtabonado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtabonado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtabonado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtabonado.Location = new System.Drawing.Point(436, 454);
            this.txtabonado.Name = "txtabonado";
            this.txtabonado.ReadOnly = true;
            this.txtabonado.Size = new System.Drawing.Size(200, 25);
            this.txtabonado.TabIndex = 21;
            this.txtabonado.TabStop = false;
            this.txtabonado.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblcapsaldo
            //
            this.lblcapsaldo.AutoSize = true;
            this.lblcapsaldo.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapsaldo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblcapsaldo.Location = new System.Drawing.Point(648, 438);
            this.lblcapsaldo.Name = "lblcapsaldo";
            this.lblcapsaldo.Size = new System.Drawing.Size(34, 12);
            this.lblcapsaldo.TabIndex = 22;
            this.lblcapsaldo.Text = "SALDO";
            //
            // txtsaldo
            //
            this.txtsaldo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtsaldo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsaldo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsaldo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.txtsaldo.Location = new System.Drawing.Point(648, 454);
            this.txtsaldo.Name = "txtsaldo";
            this.txtsaldo.ReadOnly = true;
            this.txtsaldo.Size = new System.Drawing.Size(200, 25);
            this.txtsaldo.TabIndex = 23;
            this.txtsaldo.TabStop = false;
            this.txtsaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // btnAbonar
            //
            this.btnAbonar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(111)))), ((int)(((byte)(98)))));
            this.btnAbonar.Enabled = false;
            this.btnAbonar.FlatAppearance.BorderSize = 0;
            this.btnAbonar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbonar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbonar.ForeColor = System.Drawing.Color.White;
            this.btnAbonar.Location = new System.Drawing.Point(425, 496);
            this.btnAbonar.Name = "btnAbonar";
            this.btnAbonar.Size = new System.Drawing.Size(140, 28);
            this.btnAbonar.TabIndex = 5;
            this.btnAbonar.Text = "Abonar (F2)";
            this.btnAbonar.UseVisualStyleBackColor = false;
            this.btnAbonar.Click += new System.EventHandler(this.btnAbonar_Click);
            //
            // btnCobrar
            //
            this.btnCobrar.BackColor = System.Drawing.Color.White;
            this.btnCobrar.Enabled = false;
            this.btnCobrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(111)))), ((int)(((byte)(98)))));
            this.btnCobrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCobrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCobrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(111)))), ((int)(((byte)(98)))));
            this.btnCobrar.Location = new System.Drawing.Point(577, 496);
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(140, 28);
            this.btnCobrar.TabIndex = 6;
            this.btnCobrar.Text = "Cobrar saldo (F4)";
            this.btnCobrar.UseVisualStyleBackColor = false;
            this.btnCobrar.Click += new System.EventHandler(this.btnCobrar_Click);
            //
            // btnVerAbonos
            //
            this.btnVerAbonos.BackColor = System.Drawing.Color.White;
            this.btnVerAbonos.Enabled = false;
            this.btnVerAbonos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(111)))), ((int)(((byte)(98)))));
            this.btnVerAbonos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerAbonos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerAbonos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(111)))), ((int)(((byte)(98)))));
            this.btnVerAbonos.Location = new System.Drawing.Point(729, 496);
            this.btnVerAbonos.Name = "btnVerAbonos";
            this.btnVerAbonos.Size = new System.Drawing.Size(140, 28);
            this.btnVerAbonos.TabIndex = 7;
            this.btnVerAbonos.Text = "Ver abonos (F3)";
            this.btnVerAbonos.UseVisualStyleBackColor = false;
            this.btnVerAbonos.Click += new System.EventHandler(this.btnVerAbonos_Click);
            //
            // frmVentasCredito
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(993, 540);
            this.Controls.Add(this.btnVerAbonos);
            this.Controls.Add(this.btnCobrar);
            this.Controls.Add(this.btnAbonar);
            this.Controls.Add(this.txtsaldo);
            this.Controls.Add(this.lblcapsaldo);
            this.Controls.Add(this.txtabonado);
            this.Controls.Add(this.lblcapabonado);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.lblcaptotal);
            this.Controls.Add(this.txtdias);
            this.Controls.Add(this.lblcapdias);
            this.Controls.Add(this.txtestado);
            this.Controls.Add(this.lblcapestado);
            this.Controls.Add(this.txtfecha);
            this.Controls.Add(this.lblcapfecha);
            this.Controls.Add(this.txtconcepto);
            this.Controls.Add(this.lblcapconcepto);
            this.Controls.Add(this.txtnoventa);
            this.Controls.Add(this.lblcapnoventa);
            this.Controls.Add(this.lbldetalle);
            this.Controls.Add(this.pnlsaldovencido);
            this.Controls.Add(this.pnlsaldopendiente);
            this.Controls.Add(this.pnlpendientes);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pnlbusqueda);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "frmVentasCredito";
            this.Text = "Listado de ventas al crédito";
            this.Load += new System.EventHandler(this.frmVentasCredito_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmVentasCredito_KeyDown);
            this.Controls.SetChildIndex(this.btnSalir, 0);
            this.Controls.SetChildIndex(this.pnlbusqueda, 0);
            this.Controls.SetChildIndex(this.dataGridView1, 0);
            this.Controls.SetChildIndex(this.pnlpendientes, 0);
            this.Controls.SetChildIndex(this.pnlsaldopendiente, 0);
            this.Controls.SetChildIndex(this.pnlsaldovencido, 0);
            this.Controls.SetChildIndex(this.lbldetalle, 0);
            this.Controls.SetChildIndex(this.lblcapnoventa, 0);
            this.Controls.SetChildIndex(this.txtnoventa, 0);
            this.Controls.SetChildIndex(this.lblcapconcepto, 0);
            this.Controls.SetChildIndex(this.txtconcepto, 0);
            this.Controls.SetChildIndex(this.lblcapfecha, 0);
            this.Controls.SetChildIndex(this.txtfecha, 0);
            this.Controls.SetChildIndex(this.lblcapestado, 0);
            this.Controls.SetChildIndex(this.txtestado, 0);
            this.Controls.SetChildIndex(this.lblcapdias, 0);
            this.Controls.SetChildIndex(this.txtdias, 0);
            this.Controls.SetChildIndex(this.lblcaptotal, 0);
            this.Controls.SetChildIndex(this.txttotal, 0);
            this.Controls.SetChildIndex(this.lblcapabonado, 0);
            this.Controls.SetChildIndex(this.txtabonado, 0);
            this.Controls.SetChildIndex(this.lblcapsaldo, 0);
            this.Controls.SetChildIndex(this.txtsaldo, 0);
            this.Controls.SetChildIndex(this.btnAbonar, 0);
            this.Controls.SetChildIndex(this.btnCobrar, 0);
            this.Controls.SetChildIndex(this.btnVerAbonos, 0);
            this.pnlbusqueda.ResumeLayout(false);
            this.pnlbusqueda.PerformLayout();
            this.pnlpendientes.ResumeLayout(false);
            this.pnlpendientes.PerformLayout();
            this.pnlsaldopendiente.ResumeLayout(false);
            this.pnlsaldopendiente.PerformLayout();
            this.pnlsaldovencido.ResumeLayout(false);
            this.pnlsaldovencido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlbusqueda;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbuscar;
        private System.Windows.Forms.CheckBox chkcobradas;
        private System.Windows.Forms.Label lbldesde;
        private System.Windows.Forms.DateTimePicker dtpdesde;
        private System.Windows.Forms.Label lblhasta;
        private System.Windows.Forms.DateTimePicker dtphasta;
        private System.Windows.Forms.Panel pnlpendientes;
        private System.Windows.Forms.Label lblpendientes;
        private System.Windows.Forms.Label lblcappendientes;
        private System.Windows.Forms.Panel pnlsaldopendiente;
        private System.Windows.Forms.Label lblsaldopendiente;
        private System.Windows.Forms.Label lblcapsaldopendiente;
        private System.Windows.Forms.Panel pnlsaldovencido;
        private System.Windows.Forms.Label lblsaldovencido;
        private System.Windows.Forms.Label lblcapsaldovencido;
        private System.Windows.Forms.Label lbldetalle;
        private System.Windows.Forms.Label lblcapnoventa;
        private System.Windows.Forms.TextBox txtnoventa;
        private System.Windows.Forms.Label lblcapconcepto;
        private System.Windows.Forms.TextBox txtconcepto;
        private System.Windows.Forms.Label lblcapfecha;
        private System.Windows.Forms.TextBox txtfecha;
        private System.Windows.Forms.Label lblcapestado;
        private System.Windows.Forms.TextBox txtestado;
        private System.Windows.Forms.Label lblcapdias;
        private System.Windows.Forms.TextBox txtdias;
        private System.Windows.Forms.Label lblcaptotal;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.Label lblcapabonado;
        private System.Windows.Forms.TextBox txtabonado;
        private System.Windows.Forms.Label lblcapsaldo;
        private System.Windows.Forms.TextBox txtsaldo;
        private System.Windows.Forms.Button btnAbonar;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Button btnVerAbonos;
        public System.Windows.Forms.DataGridView dataGridView1;
    }
}
