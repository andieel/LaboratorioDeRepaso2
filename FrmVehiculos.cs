using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratorioDeRepaso2
{
    public partial class FrmVehiculos : Form
    {
        public FrmVehiculos()
        {
            InitializeComponent();
        }

        private void FrmVehiculos_Load(object sender, EventArgs e)
        {
            MostrarGrillas();
        }

        private void MostrarGrillas()
        {
            dataGridViewVehiculo.DataSource = null;
            dataGridViewVehiculo.DataSource = Form1.vehiculos;
        }

        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            // Validar si la placa ya existe
            string placaNueva = textBoxPlaca.Text;
            if (Form1.vehiculos.Any(v => v.Placa == placaNueva))
            {
                MessageBox.Show("Error: Ya existe un vehículo con esa placa.");
                return;
            }

            Vehiculo vehiculo = new Vehiculo();
            vehiculo.Placa = textBoxPlaca.Text;
            vehiculo.Marca = textBoxMarca.Text;
            vehiculo.Modelo = (int)numericUpDownModelo.Value;
            vehiculo.Color = textBoxColor.Text;
            vehiculo.PrecioKilometro = numericUpDownPrecioKm.Value;

            Form1.vehiculos.Add(vehiculo);
            Form1.GuardarVehiculo();
            MostrarGrillas();
            MessageBox.Show("Vehículo guardado exitosamente.");
        }

        private void dataGridViewVehiculo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Lógica existente si la hubiera, aunque el código original lo tenía vacío o repetido
        }
    }
}
