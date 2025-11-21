using CoDataM.MVM.ViewModel;

namespace CoDataM.MVM.View;

public partial class MenuPage : ContentPage
{
	public MenuPage()
	{
        InitializeComponent();

		this.BindingContext = new MenuViewModel();
	}

   
}