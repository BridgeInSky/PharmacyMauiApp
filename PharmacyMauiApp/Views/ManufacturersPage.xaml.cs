using PharmacyMauiApp.ViewModels;

namespace PharmacyMauiApp.Views;

public partial class ManufacturersPage : ContentPage
{
    public ManufacturersPage(ManufacturersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}