namespace PharmacyMauiApp;

public partial class App : Application
{
    public App()
    {
       // InitializeComponent();
        MainPage = new MainPage();
    }
}

//namespace PharmacyMauiApp;

//public partial class App : Application
//{
//    public App()
//    {
//        InitializeComponent();
//        MainPage = new AppShell();
//    }
//}



//namespace PharmacyMauiApp;

//public partial class App : Application
//{
//    public App()
//    {
//        try
//        {
//            InitializeComponent();
//            MainPage = new AppShell();
//        }
//        catch (Exception ex)
//        {
//            // Выведем информацию об ошибке
//            Console.WriteLine($"Ошибка при инициализации приложения: {ex}");

//            // Создаем простую страницу с сообщением об ошибке
//            MainPage = new ContentPage
//            {
//                Content = new StackLayout
//                {
//                    Children =
//                    {
//                        new Label
//                        {
//                            Text = "Ошибка загрузки приложения",
//                            FontSize = 20,
//                            HorizontalOptions = LayoutOptions.Center
//                        },
//                        new Label
//                        {
//                            Text = ex.Message,
//                            FontSize = 14,
//                            HorizontalOptions = LayoutOptions.Center
//                        }
//                    },
//                    VerticalOptions = LayoutOptions.Center
//                }
//            };
//        }
//    }
//}


//namespace PharmacyMauiApp;

//public partial class App : Application
//{
//    public App()
//    {
//        InitializeComponent();
//        MainPage = new AppShell();
//    }
//}
//namespace PharmacyMauiApp;

//public partial class AppShell : Shell
//{
//    public AppShell()
//    {
//        InitializeComponent();
//    }
//}