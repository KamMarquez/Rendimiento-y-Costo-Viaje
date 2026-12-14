using System;
using System.Collections.Generic;
using System.Text;

namespace ConsumoCombustible.Models
{
    class ViajeModel
    {
		public double Kilometros { get; set; }
		public double Litros { get; set; }
		public double Precio { get; set; }

		public double CalcularRendimiento() => Kilometros / Litros;
		public double CalcularCosto() => Litros * Precio;
	}
}
