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
    public partial class FrmAlquileres : Form
    {
        public FrmAlquileres()
        {
            InitializeComponent();
        }

        private void buttonRegistarAlquiler_Click(object sender, EventArgs e)
        {
            Alquiler alquiler = new Alquiler();
            alquiler.Nit = textBoxNit.Text;
            alquiler.Placa = txtPlacaAlquiler.Text;
            alquiler.FechaAlquiler = dtpFechaAlquiler.Value;
            alquiler.FechaDevolucion = dtpFechaDevolucion.Value;
            alquiler.Kilometros = (double)numKmRecorridos.Value;

            Form1.alquileres.Add(alquiler);
            Form1.GuardarAlquiler();
            
            MessageBox.Show("Alquiler registrado correctamente.");
        }
    }
}
