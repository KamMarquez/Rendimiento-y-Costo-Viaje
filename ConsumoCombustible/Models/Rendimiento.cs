using System;
using System.Collections.Generic;
using System.Text;

namespace ConsumoCombustible.Models
{
	public class Rendimiento
	{
		public double Kilometros { get; set; }
		public double Litros { get; set; }

		public double Calcular()
		{
			return Kilometros / Litros;
		}
	}
}
