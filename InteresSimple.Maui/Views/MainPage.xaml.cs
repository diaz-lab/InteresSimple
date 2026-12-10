using InteresSimple.Maui.ViewModels;

namespace InteresSimple.Maui.View;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}

    private void Limpiar_Clicked(object sender, EventArgs e)
    {
		var vm = (MainViewModel)BindingContext;
		vm.LipiarCommand.Execute(null);
    }
}