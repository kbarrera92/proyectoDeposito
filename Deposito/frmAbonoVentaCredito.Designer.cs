namespace Deposito
{
    partial class frmAbonoVentaCredito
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtventa = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtconcepto = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtsaldo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtimporte = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 16);
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            this.label1.Text = "NO. VENTA";
            //
            // txtventa
            //
            this.txtventa.Location = new System.Drawing.Point(20, 32);
            this.txtventa.Name = "txtventa";
            this.txtventa.ReadOnly = true;
            this.txtventa.Size = new System.Drawing.Size(100, 20);
            this.txtventa.TabIndex = 1;
            this.txtventa.TabStop = false;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(140, 16);
            this.label2.Name = "label2";
            this.label2.TabIndex = 2;
            this.label2.Text = "CONCEPTO";
            //
            // txtconcepto
            //
            this.txtconcepto.Location = new System.Drawing.Point(140, 32);
            this.txtconcepto.Name = "txtconcepto";
            this.txtconcepto.ReadOnly = true;
            this.txtconcepto.Size = new System.Drawing.Size(220, 20);
            this.txtconcepto.TabIndex = 3;
            this.txtconcepto.TabStop = false;
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 72);
            this.label3.Name = "label3";
            this.label3.TabIndex = 4;
            this.label3.Text = "SALDO PENDIENTE";
            //
            // txtsaldo
            //
            this.txtsaldo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtsaldo.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.txtsaldo.Location = new System.Drawing.Point(20, 88);
            this.txtsaldo.Name = "txtsaldo";
            this.txtsaldo.ReadOnly = true;
            this.txtsaldo.Size = new System.Drawing.Size(340, 32);
            this.txtsaldo.TabIndex = 5;
            this.txtsaldo.TabStop = false;
            this.txtsaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 134);
            this.label4.Name = "label4";
            this.label4.TabIndex = 6;
            this.label4.Text = "IMPORTE DEL ABONO";
            //
            // txtimporte
            //
            this.txtimporte.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtimporte.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.txtimporte.Location = new System.Drawing.Point(20, 150);
            this.txtimporte.Name = "txtimporte";
            this.txtimporte.Size = new System.Drawing.Size(340, 32);
            this.txtimporte.TabIndex = 0;
            this.txtimporte.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(108, 204);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(140, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "Abonar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(260, 204);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 28);
            this.button2.TabIndex = 2;
            this.button2.Text = "Cancelar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // frmAbonoVentaCredito
            //
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.button2;
            this.ClientSize = new System.Drawing.Size(380, 252);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtimporte);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtsaldo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtconcepto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtventa);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAbonoVentaCredito";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Abono a venta al crédito";
            this.Load += new System.EventHandler(this.frmAbonoVentaCredito_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtventa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtconcepto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtsaldo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtimporte;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
