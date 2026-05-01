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
        // Listas para manejar los datos en memoria - ahora estáticas para acceso global
        public static List<Cliente> clientes = new List<Cliente>();
        public static List<Vehiculo> vehiculos = new List<Vehiculo>();
        public static List<Alquiler> alquileres = new List<Alquiler>();

        public Form1()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // Cargar datos al iniciar el programa
            LeerClientes();
            LeerVehiculos();
            LeerAlquileres();
        }

        public static void LeerClientes()
        {
            string fileName = "Clientes.txt";
            if (!File.Exists(fileName)) return;

            clientes.Clear();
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

        public static void LeerVehiculos()
        {
            string fileName = "Vehiculos.txt";
            if (!File.Exists(fileName)) return;

            vehiculos.Clear();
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

        public static void LeerAlquileres()
        {
            string fileName = "Alquileres.txt";
            if (!File.Exists(fileName)) return;

            alquileres.Clear();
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
        
        public static void GuardarVehiculo()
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

        public static void GuardarAlquiler()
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

        private void vehiculosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmVehiculos frm = new FrmVehiculos();
            frm.MdiParent = this;
            frm.Show();
        }

        private void alquileresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAlquileres frm = new FrmAlquileres();
            frm.MdiParent = this;
            frm.Show();
        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmReportes frm = new FrmReportes();
            frm.MdiParent = this;
            frm.Show();
        }
    }
    }


