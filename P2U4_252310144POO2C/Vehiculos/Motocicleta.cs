using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2U4_252310144POO2C.Vehiculos
{
    internal class Motocicleta : Vehiculo
    {
        public int Cilindrada { get; set; }
        public override decimal CalcularCosto()
        {
            return base.CalcularCosto() + ((decimal)Cilindrada * 1.25m);
        }

        public override string ToString()
        {
            return $"{base.ToString()} {Cilindrada}";
        }
    }
}
