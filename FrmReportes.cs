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
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            CalcularReporte();
            MostrarGrillas();
        }

        private void MostrarGrillas()
        {
            dataGridViewClientes.DataSource = null;
            dataGridViewClientes.DataSource = Form1.clientes;
        }

        private void CalcularReporte()
        {
            List<ReporteAlquiler> listaReporte = new List<ReporteAlquiler>();
            double maxKm = 0;

            foreach (var alq in Form1.alquileres)
            {
                // Buscamos los datos cruzados
                var cliente = Form1.clientes.FirstOrDefault(c => c.Nit == alq.Nit);
                var vehiculo = Form1.vehiculos.FirstOrDefault(v => v.Placa == alq.Placa);

                if (cliente != null && vehiculo != null)
                {
                    decimal total = (decimal)alq.Kilometros * vehiculo.PrecioKilometro;

                    listaReporte.Add(new ReporteAlquiler
                    {
                        NombreCliente = cliente.Nombre,
                        Marca = vehiculo.Marca,
                        Modelo = vehiculo.Modelo,
                        Placa = vehiculo.Placa,
                        FechaDevolucion = alq.FechaDevolucion,
                        TotalPagar = total
                    });

                    // Validar el récord de kilómetros
                    if (alq.Kilometros > maxKm)
                    {
                        maxKm = alq.Kilometros;
                    }
                }
            }

            dataGridViewReporte.DataSource = null;
            dataGridViewReporte.DataSource = listaReporte;
            labelMaxKilometros.Text = maxKm.ToString();
        }
    }
}
