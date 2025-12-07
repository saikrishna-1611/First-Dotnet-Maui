using MAUI.ViewModels;

namespace MAUI.Pages;

public partial class RegisterPage : ContentPage
{
	public RegisterPage(RegisterViewModel viewModel)
	{
		InitializeComponent();
		
		BindingContext = viewModel;

	}
}