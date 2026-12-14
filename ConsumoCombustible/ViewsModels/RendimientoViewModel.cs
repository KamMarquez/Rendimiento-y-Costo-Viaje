using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ConsumoCombustible.Models;

namespace ConsumoCombustible.ViewModels
{
	public class RendimientoViewModel : INotifyPropertyChanged
	{
		private string _km = "";
		private string _litros = "";
		private string _precio = "";
		private string _rendimientoTexto = "";
		private string _costoTexto = "";
		private string _nivel = "";
		private string _mensaje = "";

		public string Km { get => _km; set { _km = value; OnPropertyChanged(); } }
		public string Litros { get => _litros; set { _litros = value; OnPropertyChanged(); } }
		public string Precio { get => _precio; set { _precio = value; OnPropertyChanged(); } }

		public string RendimientoTexto { get => _rendimientoTexto; set { _rendimientoTexto = value; OnPropertyChanged(); } }
		public string CostoTexto { get => _costoTexto; set { _costoTexto = value; OnPropertyChanged(); } }
		public string Nivel { get => _nivel; set { _nivel = value; OnPropertyChanged(); } }
		public string Mensaje { get => _mensaje; set { _mensaje = value; OnPropertyChanged(); } }

		public ICommand CalcularCommand { get; }

		public RendimientoViewModel()
		{
			CalcularCommand = new Command(Calcular);
		}

		private void Calcular()
		{
			// Limpiar resultados anteriores
			RendimientoTexto = "";
			CostoTexto = "";
			Nivel = "";
			Mensaje = "";

			if (!TryLeer(Km, out double km) ||
				!TryLeer(Litros, out double litros) ||
				!TryLeer(Precio, out double precio))
			{
				Mensaje = "Captura distancia, litros y precio con números válidos.";
				return;
			}

			if (km <= 0 || litros <= 0 || precio <= 0)
			{
				Mensaje = "Distancia, litros y precio deben ser mayores que cero.";
				return;
			}

			var viaje = new ViajeModel { Kilometros = km, Litros = litros, Precio = precio };
			double rendimiento = viaje.CalcularRendimiento();
			double costo = viaje.CalcularCosto();

			Nivel = ObtenerNivel(rendimiento);
			RendimientoTexto = rendimiento.ToString("F2", CultureInfo.InvariantCulture) + " km/L";
			CostoTexto = "$" + costo.ToString("F2", CultureInfo.InvariantCulture);
		}

		private static string ObtenerNivel(double rendimiento)
		{
			if (rendimiento < 8) return "Bajo";
			if (rendimiento < 12) return "Moderado";
			if (rendimiento < 16) return "Bueno";
			return "Alto";
		}

		private static bool TryLeer(string texto, out double valor)
		{
			valor = 0;
			if (string.IsNullOrWhiteSpace(texto)) return false;
			texto = texto.Trim().Replace(',', '.');
			return double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out valor)
				   && double.IsFinite(valor);
		}

		public event PropertyChangedEventHandler? PropertyChanged;
		private void OnPropertyChanged([CallerMemberName] string? nombre = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
		}
	}
}