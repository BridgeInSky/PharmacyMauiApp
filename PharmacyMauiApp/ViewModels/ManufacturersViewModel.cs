using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmacyMauiApp.Data;
using PharmacyMauiApp.Models;
using PharmacyMauiApp.Views;

namespace PharmacyMauiApp.ViewModels;

public partial class ManufacturersViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private List<Manufacturer> _manufacturers;

    public ManufacturersViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "Производители";
        LoadManufacturers();
    }

    // Команда для обновления списка (добавлена)
    [RelayCommand]
    private async Task LoadManufacturersAsync()
    {
        IsBusy = true;
        Manufacturers = await _databaseService.GetManufacturersAsync();
        IsBusy = false;
    }

    private async void LoadManufacturers()
    {
        IsBusy = true;
        Manufacturers = await _databaseService.GetManufacturersAsync();
        IsBusy = false;
    }

    [RelayCommand]
    private async Task AddManufacturer()
    {
        await Shell.Current.GoToAsync($"//{nameof(ManufacturerDetailPage)}");
    }

    [RelayCommand]
    private async Task EditManufacturer(Manufacturer manufacturer)
    {
        if (manufacturer == null) return;

        await Shell.Current.GoToAsync($"//{nameof(ManufacturerDetailPage)}?Id={manufacturer.Id}");
    }

    [RelayCommand]
    private async Task DeleteManufacturer(Manufacturer manufacturer)
    {
        if (manufacturer == null) return;

        bool answer = await Application.Current.MainPage.DisplayAlert(
            "Удаление",
            $"Удалить производителя {manufacturer.Name}?",
            "Да",
            "Нет");

        if (answer)
        {
            await _databaseService.DeleteManufacturerAsync(manufacturer);
            await LoadManufacturersAsync(); // Используем команду
        }
    }
}