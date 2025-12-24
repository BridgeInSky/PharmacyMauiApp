namespace PharmacyMauiApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }
}

//namespace PharmacyMauiApp;

//public partial class AppShell : Shell
//{
//    public AppShell()
//    {
//        try
//        {
//            InitializeComponent();
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Ошибка инициализации AppShell: {ex.Message}");

//            // Создаем простой Shell вручную
//            this.Items.Add(new ShellContent
//            {
//                Title = "Производители",
//                Content = new ManufacturersPage(ServiceLocator.GetService<ManufacturersViewModel>())
//            });
//        }
//    }
//}