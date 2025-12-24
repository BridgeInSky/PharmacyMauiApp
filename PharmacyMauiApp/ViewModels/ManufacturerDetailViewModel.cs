using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmacyMauiApp.Data;
using PharmacyMauiApp.Models;

namespace PharmacyMauiApp.ViewModels;

public partial class ManufacturerDetailViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private Manufacturer _manufacturer;

    public ManufacturerDetailViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        Manufacturer = new Manufacturer();
        Title = "Новый производитель";
    }

    public async void LoadManufacturer(int id)
    {
        if (id > 0)
        {
            // Загружаем существующего производителя из БД
            Manufacturer = await _databaseService.GetManufacturerAsync(id);
            if (Manufacturer != null)
            {
                Title = $"Редактирование: {Manufacturer.Name}";
            }
        }
        else
        {
            Manufacturer = new Manufacturer();
            Title = "Новый производитель";
        }
    }

    [RelayCommand]
    private async Task SaveManufacturer()
    {
        if (string.IsNullOrWhiteSpace(Manufacturer.Name))
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", "Введите название производителя", "OK");
            return;
        }

        if (Manufacturer.Id == 0)
            await _databaseService.AddManufacturerAsync(Manufacturer);
        else
            await _databaseService.UpdateManufacturerAsync(Manufacturer);

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task Cancel()
    {
        await Shell.Current.GoToAsync("..");
    }
}