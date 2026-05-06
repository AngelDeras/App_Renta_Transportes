using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2U4_252310144POO2C
{
    internal class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }

        public virtual decimal CalcularCosto()
        {
            return 986.99m;
        }

        public override string ToString()
        {
            return $"Marca: {Marca} | Modelo: {Modelo} | Año: {Anio}";
        }
    }
}
