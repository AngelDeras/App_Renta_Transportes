using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2U4_252310144POO2C.Vehiculos
{
    internal class Auto : Vehiculo
    {
        public override decimal CalcularCosto()
        {
            if (this.Anio > 2020)
                return base.CalcularCosto() + 2000m;

            return base.CalcularCosto();
        }
    }
}
