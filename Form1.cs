using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratorioDeRepaso2
{
    public partial class Form1 : Form
    {
        // Listas para manejar los datos en memoria
        List<Cliente> clientes = new List<Cliente>();
        List<Vehiculo> vehiculos = new List<Vehiculo>();
        List<Alquiler> alquileres = new List<Alquiler>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // Cargar datos al iniciar el programa
            LeerClientes();
            LeerVehiculos();
            LeerAlquileres();

            // Mostrar en los GridViews correspondientes
            MostrarGrillas();
            CalcularReporte();
        }
            
        

        private void LeerClientes()
        {
            string fileName = "Clientes.txt";
            if (!File.Exists(fileName)) return;

            using (FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(stream))
            {
                while (reader.Peek() > -1)
                {
                    Cliente cliente = new Cliente();
                    cliente.Nit = reader.ReadLine();
                    cliente.Nombre = reader.ReadLine();
                    cliente.Direccion = reader.ReadLine();
                    clientes.Add(cliente);
                }
            }
        }

        private void LeerVehiculos()
        {
            string fileName = "Vehiculos.txt";
            if (!File.Exists(fileName)) return;

            using (FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(stream))
            {
                while (reader.Peek() > -1)
                {
                    Vehiculo vehiculo = new Vehiculo();
                    vehiculo.Placa = reader.ReadLine();
                    vehiculo.Marca = reader.ReadLine();
                    vehiculo.Modelo = Convert.ToInt32(reader.ReadLine());
                    vehiculo.Color = reader.ReadLine();
                    vehiculo.PrecioKilometro = Convert.ToDecimal(reader.ReadLine());
                    vehiculos.Add(vehiculo);
                }
            }
        }

        private void LeerAlquileres()
        {
            string fileName = "Alquileres.txt";
            if (!File.Exists(fileName)) return;

            using (FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(stream))
            {
                while (reader.Peek() > -1)
                {
                    Alquiler alquiler = new Alquiler();
                    alquiler.Nit = reader.ReadLine();
                    alquiler.Placa = reader.ReadLine();
                    alquiler.FechaAlquiler = DateTime.Parse(reader.ReadLine());
                    alquiler.FechaDevolucion = DateTime.Parse(reader.ReadLine());
                    alquiler.Kilometros = Convert.ToDouble(reader.ReadLine());
                    alquileres.Add(alquiler);
                }
            }
        }
        
        private void GuardarVehiculo()
        {
            using (FileStream stream = new FileStream("Vehiculos.txt", FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(stream))
            {
                foreach (var v in vehiculos)
                {
                    writer.WriteLine(v.Placa);
                    writer.WriteLine(v.Marca);
                    writer.WriteLine(v.Modelo);
                    writer.WriteLine(v.Color);
                    writer.WriteLine(v.PrecioKilometro);
                }
            }
        }

        private void GuardarAlquiler()
        {
            using (FileStream stream = new FileStream("Alquileres.txt", FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(stream))
            {
                foreach (var a in alquileres)
                {
                    writer.WriteLine(a.Nit);
                    writer.WriteLine(a.Placa);
                    writer.WriteLine(a.FechaAlquiler);
                    writer.WriteLine(a.FechaDevolucion);
                    writer.WriteLine(a.Kilometros);
                }
            }
        }

        private void dataGridViewVehiculo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Validar si la placa ya existe
            string placaNueva = textBoxPlaca.Text;
            if (vehiculos.Any(v => v.Placa == placaNueva))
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

            vehiculos.Add(vehiculo);
            GuardarVehiculo();
            MostrarGrillas();
            MessageBox.Show("Vehículo guardado exitosamente.");
        }

        private void MostrarGrillas()
        {
            dataGridViewVehiculo.DataSource = null;
            dataGridViewVehiculo.DataSource = vehiculos;

            dataGridViewClientes.DataSource = null;
            dataGridViewClientes.DataSource = clientes;
        }

        private void CalcularReporte()
        {
            List<ReporteAlquiler> listaReporte = new List<ReporteAlquiler>();
            double maxKm = 0;

            foreach (var alq in alquileres)
            {
                // Buscamos los datos cruzados
                var cliente = clientes.FirstOrDefault(c => c.Nit == alq.Nit);
                var vehiculo = vehiculos.FirstOrDefault(v => v.Placa == alq.Placa);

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

        private void buttonRegistarAlquiler_Click(object sender, EventArgs e)
        {
            
            Alquiler alquiler = new Alquiler();
            alquiler.Nit = textBoxNit.Text;
            alquiler.Placa = txtPlacaAlquiler.Text;
            alquiler.FechaAlquiler = dtpFechaAlquiler.Value;
            alquiler.FechaDevolucion = dtpFechaDevolucion.Value;
            alquiler.Kilometros = (double)numKmRecorridos.Value;

            alquileres.Add(alquiler);
            GuardarAlquiler();
            CalcularReporte();
            MessageBox.Show("Alquiler registrado correctamente.");
        }

       
    }
    }


