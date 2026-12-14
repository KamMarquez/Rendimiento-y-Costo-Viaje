using ConsumoCombustible.ViewModels;

namespace ConsumoCombustible.Views
{
	public partial class MainPage : ContentPage
	{
		public MainPage()
		{
			InitializeComponent();
			BindingContext = new RendimientoViewModel();
		}
	}
}