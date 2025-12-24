using PharmacyMauiApp.ViewModels;

namespace PharmacyMauiApp.Views;

public partial class ManufacturerDetailPage : ContentPage
{
    private readonly ManufacturerDetailViewModel _viewModel;

    public ManufacturerDetailPage(ManufacturerDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Получаем параметры из Query String
        if (Shell.Current.CurrentState?.Location is Uri uri)
        {
            var queryParameters = System.Web.HttpUtility.ParseQueryString(uri.Query);

            if (int.TryParse(queryParameters["Id"], out int manufacturerId))
            {
                _viewModel.LoadManufacturer(manufacturerId);
            }
        }
    }
}