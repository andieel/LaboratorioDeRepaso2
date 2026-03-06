namespace LaboratorioDeRepaso2
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.buttonGuardar = new System.Windows.Forms.Button();
            this.dataGridViewVehiculo = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.labelColor = new System.Windows.Forms.Label();
            this.labelModelo = new System.Windows.Forms.Label();
            this.labelMarca = new System.Windows.Forms.Label();
            this.labelPlaca = new System.Windows.Forms.Label();
            this.numericUpDownPrecioKm = new System.Windows.Forms.NumericUpDown();
            this.textBoxColor = new System.Windows.Forms.TextBox();
            this.numericUpDownModelo = new System.Windows.Forms.NumericUpDown();
            this.textBoxMarca = new System.Windows.Forms.TextBox();
            this.textBoxPlaca = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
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
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.labelMaxKilometros = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewReporte = new System.Windows.Forms.DataGridView();
            this.dataGridViewClientes = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVehiculo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPrecioKm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownModelo)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKmRecorridos)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReporte)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClientes)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(7, 23);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(785, 417);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.buttonGuardar);
            this.tabPage1.Controls.Add(this.dataGridViewVehiculo);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.labelColor);
            this.tabPage1.Controls.Add(this.labelModelo);
            this.tabPage1.Controls.Add(this.labelMarca);
            this.tabPage1.Controls.Add(this.labelPlaca);
            this.tabPage1.Controls.Add(this.numericUpDownPrecioKm);
            this.tabPage1.Controls.Add(this.textBoxColor);
            this.tabPage1.Controls.Add(this.numericUpDownModelo);
            this.tabPage1.Controls.Add(this.textBoxMarca);
            this.tabPage1.Controls.Add(this.textBoxPlaca);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(777, 388);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Vehiculos";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // buttonGuardar
            // 
            this.buttonGuardar.Location = new System.Drawing.Point(342, 339);
            this.buttonGuardar.Name = "buttonGuardar";
            this.buttonGuardar.Size = new System.Drawing.Size(113, 27);
            this.buttonGuardar.TabIndex = 11;
            this.buttonGuardar.Text = "Guardar";
            this.buttonGuardar.UseVisualStyleBackColor = true;
            // 
            // dataGridViewVehiculo
            // 
            this.dataGridViewVehiculo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewVehiculo.Location = new System.Drawing.Point(460, 22);
            this.dataGridViewVehiculo.Name = "dataGridViewVehiculo";
            this.dataGridViewVehiculo.RowHeadersWidth = 51;
            this.dataGridViewVehiculo.RowTemplate.Height = 24;
            this.dataGridViewVehiculo.Size = new System.Drawing.Size(228, 292);
            this.dataGridViewVehiculo.TabIndex = 10;
            this.dataGridViewVehiculo.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewVehiculo_CellContentClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 297);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Precio Kilometro ";
            // 
            // labelColor
            // 
            this.labelColor.AutoSize = true;
            this.labelColor.Location = new System.Drawing.Point(27, 242);
            this.labelColor.Name = "labelColor";
            this.labelColor.Size = new System.Drawing.Size(39, 16);
            this.labelColor.TabIndex = 8;
            this.labelColor.Text = "Color";
            // 
            // labelModelo
            // 
            this.labelModelo.AutoSize = true;
            this.labelModelo.Location = new System.Drawing.Point(24, 170);
            this.labelModelo.Name = "labelModelo";
            this.labelModelo.Size = new System.Drawing.Size(56, 16);
            this.labelModelo.TabIndex = 7;
            this.labelModelo.Text = "Modelo ";
            this.labelModelo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // labelMarca
            // 
            this.labelMarca.AutoSize = true;
            this.labelMarca.Location = new System.Drawing.Point(24, 109);
            this.labelMarca.Name = "labelMarca";
            this.labelMarca.Size = new System.Drawing.Size(45, 16);
            this.labelMarca.TabIndex = 6;
            this.labelMarca.Text = "Marca";
            // 
            // labelPlaca
            // 
            this.labelPlaca.AutoSize = true;
            this.labelPlaca.Location = new System.Drawing.Point(24, 30);
            this.labelPlaca.Name = "labelPlaca";
            this.labelPlaca.Size = new System.Drawing.Size(42, 16);
            this.labelPlaca.TabIndex = 5;
            this.labelPlaca.Text = "Placa";
            // 
            // numericUpDownPrecioKm
            // 
            this.numericUpDownPrecioKm.DecimalPlaces = 2;
            this.numericUpDownPrecioKm.Location = new System.Drawing.Point(149, 295);
            this.numericUpDownPrecioKm.Name = "numericUpDownPrecioKm";
            this.numericUpDownPrecioKm.Size = new System.Drawing.Size(196, 22);
            this.numericUpDownPrecioKm.TabIndex = 4;
            // 
            // textBoxColor
            // 
            this.textBoxColor.Location = new System.Drawing.Point(149, 239);
            this.textBoxColor.Name = "textBoxColor";
            this.textBoxColor.Size = new System.Drawing.Size(196, 22);
            this.textBoxColor.TabIndex = 3;
            // 
            // numericUpDownModelo
            // 
            this.numericUpDownModelo.Location = new System.Drawing.Point(149, 168);
            this.numericUpDownModelo.Name = "numericUpDownModelo";
            this.numericUpDownModelo.Size = new System.Drawing.Size(196, 22);
            this.numericUpDownModelo.TabIndex = 2;
            // 
            // textBoxMarca
            // 
            this.textBoxMarca.Location = new System.Drawing.Point(149, 103);
            this.textBoxMarca.Name = "textBoxMarca";
            this.textBoxMarca.Size = new System.Drawing.Size(196, 22);
            this.textBoxMarca.TabIndex = 1;
            // 
            // textBoxPlaca
            // 
            this.textBoxPlaca.Location = new System.Drawing.Point(149, 24);
            this.textBoxPlaca.Name = "textBoxPlaca";
            this.textBoxPlaca.Size = new System.Drawing.Size(196, 22);
            this.textBoxPlaca.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.buttonRegistarAlquiler);
            this.tabPage2.Controls.Add(this.numKmRecorridos);
            this.tabPage2.Controls.Add(this.labelKmRecorridos);
            this.tabPage2.Controls.Add(this.labelFechaDev);
            this.tabPage2.Controls.Add(this.labelfechaAlquiler);
            this.tabPage2.Controls.Add(this.labelPlacaV);
            this.tabPage2.Controls.Add(this.labelNit);
            this.tabPage2.Controls.Add(this.dtpFechaDevolucion);
            this.tabPage2.Controls.Add(this.dtpFechaAlquiler);
            this.tabPage2.Controls.Add(this.txtPlacaAlquiler);
            this.tabPage2.Controls.Add(this.textBoxNit);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(777, 388);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Alquileres";
            this.tabPage2.UseVisualStyleBackColor = true;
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
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.labelMaxKilometros);
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Controls.Add(this.dataGridViewReporte);
            this.tabPage3.Controls.Add(this.dataGridViewClientes);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(777, 388);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Reporte y clientes";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // labelMaxKilometros
            // 
            this.labelMaxKilometros.AutoSize = true;
            this.labelMaxKilometros.Location = new System.Drawing.Point(303, 329);
            this.labelMaxKilometros.Name = "labelMaxKilometros";
            this.labelMaxKilometros.Size = new System.Drawing.Size(12, 16);
            this.labelMaxKilometros.TabIndex = 3;
            this.labelMaxKilometros.Text = "\"";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 329);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Récord de Kilómetros recorridos:";
            // 
            // dataGridViewReporte
            // 
            this.dataGridViewReporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReporte.Location = new System.Drawing.Point(406, 14);
            this.dataGridViewReporte.Name = "dataGridViewReporte";
            this.dataGridViewReporte.RowHeadersWidth = 51;
            this.dataGridViewReporte.RowTemplate.Height = 24;
            this.dataGridViewReporte.Size = new System.Drawing.Size(327, 297);
            this.dataGridViewReporte.TabIndex = 1;
            // 
            // dataGridViewClientes
            // 
            this.dataGridViewClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClientes.Location = new System.Drawing.Point(51, 14);
            this.dataGridViewClientes.Name = "dataGridViewClientes";
            this.dataGridViewClientes.RowHeadersWidth = 51;
            this.dataGridViewClientes.RowTemplate.Height = 24;
            this.dataGridViewClientes.Size = new System.Drawing.Size(327, 297);
            this.dataGridViewClientes.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVehiculo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPrecioKm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownModelo)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKmRecorridos)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReporte)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClientes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelColor;
        private System.Windows.Forms.Label labelModelo;
        private System.Windows.Forms.Label labelMarca;
        private System.Windows.Forms.Label labelPlaca;
        private System.Windows.Forms.NumericUpDown numericUpDownPrecioKm;
        private System.Windows.Forms.TextBox textBoxColor;
        private System.Windows.Forms.NumericUpDown numericUpDownModelo;
        private System.Windows.Forms.TextBox textBoxMarca;
        private System.Windows.Forms.TextBox textBoxPlaca;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button buttonGuardar;
        private System.Windows.Forms.DataGridView dataGridViewVehiculo;
        private System.Windows.Forms.Label labelPlacaV;
        private System.Windows.Forms.Label labelNit;
        private System.Windows.Forms.DateTimePicker dtpFechaDevolucion;
        private System.Windows.Forms.DateTimePicker dtpFechaAlquiler;
        private System.Windows.Forms.TextBox txtPlacaAlquiler;
        private System.Windows.Forms.TextBox textBoxNit;
        private System.Windows.Forms.Label labelFechaDev;
        private System.Windows.Forms.Label labelfechaAlquiler;
        private System.Windows.Forms.Label labelKmRecorridos;
        private System.Windows.Forms.NumericUpDown numKmRecorridos;
        private System.Windows.Forms.Button buttonRegistarAlquiler;
        private System.Windows.Forms.Label labelMaxKilometros;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewReporte;
        private System.Windows.Forms.DataGridView dataGridViewClientes;
    }
}

