using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioDeRepaso2
{
    internal class ReporteAlquiler
    {
        string nombreCliente;
        string marca;
        int modelo;
        string placa;
        DateTime fechaDevolucion;
        decimal totalPagar;

        public string NombreCliente { get => nombreCliente; set => nombreCliente = value; }
        public string Marca { get => marca; set => marca = value; }
        public int Modelo { get => modelo; set => modelo = value; }
        public string Placa { get => placa; set => placa = value; }
        public DateTime FechaDevolucion { get => fechaDevolucion; set => fechaDevolucion = value; }
        public decimal TotalPagar { get => totalPagar; set => totalPagar = value; }
    }
}
