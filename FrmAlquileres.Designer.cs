namespace LaboratorioDeRepaso2
{
    partial class FrmAlquileres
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
            this.buttonRegistarAlquiler = new System.Windows.Forms.Button();
            this.numKmRecorridos = new System.Windows.Forms.NumericUpDown();
            this.labelKmRecorridos = new System.Windows.Forms.Label();
            this.labelFechaDev = new System.Windows.Forms.Label();
            this.labelfechaAlquiler = new System.Windows.Forms.Label();
            this.labelPlacaV = new System.Windows.Forms.Label();
            this.labelNit = new System.Windows.Forms.Label();
            this.dtpFechaDevolucion = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaAlquiler = new System.Windows.Forms.DateTimePicker();
            this.txtPlacaAlquiler = new System.Windows.Forms.TextBox();
            this.textBoxNit = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numKmRecorridos)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonRegistarAlquiler
            // 
            this.buttonRegistarAlquiler.Location = new System.Drawing.Point(452, 159);
            this.buttonRegistarAlquiler.Name = "buttonRegistarAlquiler";
            this.buttonRegistarAlquiler.Size = new System.Drawing.Size(207, 45);
            this.buttonRegistarAlquiler.TabIndex = 11;
            this.buttonRegistarAlquiler.Text = "Guardar Alquiler";
            this.buttonRegistarAlquiler.UseVisualStyleBackColor = true;
            this.buttonRegistarAlquiler.Click += new System.EventHandler(this.buttonRegistarAlquiler_Click);
            // 
            // numKmRecorridos
            // 
            this.numKmRecorridos.Location = new System.Drawing.Point(165, 307);
            this.numKmRecorridos.Name = "numKmRecorridos";
            this.numKmRecorridos.Size = new System.Drawing.Size(176, 22);
            this.numKmRecorridos.TabIndex = 10;
            // 
            // labelKmRecorridos
            // 
            this.labelKmRecorridos.AutoSize = true;
            this.labelKmRecorridos.Location = new System.Drawing.Point(37, 309);
            this.labelKmRecorridos.Name = "labelKmRecorridos";
            this.labelKmRecorridos.Size = new System.Drawing.Size(90, 16);
            this.labelKmRecorridos.TabIndex = 9;
            this.labelKmRecorridos.Text = "Km recorridos";
            // 
            // labelFechaDev
            // 
            this.labelFechaDev.AutoSize = true;
            this.labelFechaDev.Location = new System.Drawing.Point(37, 241);
            this.labelFechaDev.Name = "labelFechaDev";
            this.labelFechaDev.Size = new System.Drawing.Size(116, 16);
            this.labelFechaDev.TabIndex = 8;
            this.labelFechaDev.Text = "Fecha Devolucion";
            // 
            // labelfechaAlquiler
            // 
            this.labelfechaAlquiler.AutoSize = true;
            this.labelfechaAlquiler.Location = new System.Drawing.Point(37, 176);
            this.labelfechaAlquiler.Name = "labelfechaAlquiler";
            this.labelfechaAlquiler.Size = new System.Drawing.Size(93, 16);
            this.labelfechaAlquiler.TabIndex = 7;
            this.labelfechaAlquiler.Text = "Fecha Alquiler";
            // 
            // labelPlacaV
            // 
            this.labelPlacaV.AutoSize = true;
            this.labelPlacaV.Location = new System.Drawing.Point(37, 124);
            this.labelPlacaV.Name = "labelPlacaV";
            this.labelPlacaV.Size = new System.Drawing.Size(42, 16);
            this.labelPlacaV.TabIndex = 6;
            this.labelPlacaV.Text = "Placa";
            // 
            // labelNit
            // 
            this.labelNit.AutoSize = true;
            this.labelNit.Location = new System.Drawing.Point(37, 49);
            this.labelNit.Name = "labelNit";
            this.labelNit.Size = new System.Drawing.Size(23, 16);
            this.labelNit.TabIndex = 5;
            this.labelNit.Text = "Nit";
            // 
            // dtpFechaDevolucion
            // 
            this.dtpFechaDevolucion.Location = new System.Drawing.Point(165, 241);
            this.dtpFechaDevolucion.Name = "dtpFechaDevolucion";
            this.dtpFechaDevolucion.Size = new System.Drawing.Size(176, 22);
            this.dtpFechaDevolucion.TabIndex = 3;
            // 
            // dtpFechaAlquiler
            // 
            this.dtpFechaAlquiler.Location = new System.Drawing.Point(165, 171);
            this.dtpFechaAlquiler.Name = "dtpFechaAlquiler";
            this.dtpFechaAlquiler.Size = new System.Drawing.Size(176, 22);
            this.dtpFechaAlquiler.TabIndex = 2;
            // 
            // txtPlacaAlquiler
            // 
            this.txtPlacaAlquiler.Location = new System.Drawing.Point(169, 118);
            this.txtPlacaAlquiler.Name = "txtPlacaAlquiler";
            this.txtPlacaAlquiler.Size = new System.Drawing.Size(173, 22);
            this.txtPlacaAlquiler.TabIndex = 1;
            // 
            // textBoxNit
            // 
            this.textBoxNit.Location = new System.Drawing.Point(169, 43);
            this.textBoxNit.Name = "textBoxNit";
            this.textBoxNit.Size = new System.Drawing.Size(173, 22);
            this.textBoxNit.TabIndex = 0;
            // 
            // FrmAlquileres
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(716, 395);
            this.Controls.Add(this.buttonRegistarAlquiler);
            this.Controls.Add(this.numKmRecorridos);
            this.Controls.Add(this.labelKmRecorridos);
            this.Controls.Add(this.labelFechaDev);
            this.Controls.Add(this.labelfechaAlquiler);
            this.Controls.Add(this.labelPlacaV);
            this.Controls.Add(this.labelNit);
            this.Controls.Add(this.dtpFechaDevolucion);
            this.Controls.Add(this.dtpFechaAlquiler);
            this.Controls.Add(this.txtPlacaAlquiler);
            this.Controls.Add(this.textBoxNit);
            this.Name = "FrmAlquileres";
            this.Text = "Registro de Alquileres";
            ((System.ComponentModel.ISupportInitialize)(this.numKmRecorridos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button buttonRegistarAlquiler;
        private System.Windows.Forms.NumericUpDown numKmRecorridos;
        private System.Windows.Forms.Label labelKmRecorridos;
        private System.Windows.Forms.Label labelFechaDev;
        private System.Windows.Forms.Label labelfechaAlquiler;
        private System.Windows.Forms.Label labelPlacaV;
        private System.Windows.Forms.Label labelNit;
        private System.Windows.Forms.DateTimePicker dtpFechaDevolucion;
        private System.Windows.Forms.DateTimePicker dtpFechaAlquiler;
        private System.Windows.Forms.TextBox txtPlacaAlquiler;
        private System.Windows.Forms.TextBox textBoxNit;
    }
}
