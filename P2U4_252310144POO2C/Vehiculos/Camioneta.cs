using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2U4_252310144POO2C.Vehiculos
{
    internal class Camioneta : Vehiculo
    {
        public double CapacidadCarga { get; set; }

        public override decimal CalcularCosto()
        {
            return base.CalcularCosto() + ((decimal)this.CapacidadCarga * 125m);
        }

        public override string ToString()
        {
            return $"{base.ToString()} {CapacidadCarga}";
        }
    }
}
