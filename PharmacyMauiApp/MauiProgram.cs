//using Microsoft.EntityFrameworkCore;
//using PharmacyMauiApp.Data;
//using PharmacyMauiApp.ViewModels;
//using PharmacyMauiApp.Views;

//namespace PharmacyMauiApp;

//public static class MauiProgram
//{
//    public static MauiApp CreateMauiApp()
//    {
//        var builder = MauiApp.CreateBuilder();
//        builder
//            .UseMauiApp<App>()
//            .ConfigureFonts(fonts =>
//            {
//                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
//                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
//            });

//#if DEBUG
//        // Убрать строку с AddDebug() - он больше не поддерживается в .NET 8 для MAUI
//        // Вместо этого можно использовать стандартное логирование
//        // builder.Logging.AddDebug(); // ← ЭТУ СТРОКУ НУЖНО УДАЛИТЬ
//#endif

//        // Регистрация БД
//        builder.Services.AddDbContext<PharmacyDbContext>(options =>
//            options.UseSqlite($"Filename={Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "pharmacy.db")}"));

//        // Регистрация сервисов
//        builder.Services.AddSingleton<DatabaseService>();

//        // Регистрация ViewModels
//        builder.Services.AddTransient<ManufacturersViewModel>();
//        builder.Services.AddTransient<ManufacturerDetailViewModel>();

//        // Регистрация страниц
//        builder.Services.AddTransient<ManufacturersPage>();
//        builder.Services.AddTransient<ManufacturerDetailPage>();

//        return builder.Build();
//    }
//}



using Microsoft.EntityFrameworkCore;
using PharmacyMauiApp.Data;
using PharmacyMauiApp.ViewModels;
using PharmacyMauiApp.Views;

namespace PharmacyMauiApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Регистрация БД
        builder.Services.AddDbContext<PharmacyDbContext>(options =>
            options.UseSqlite($"Filename={Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "pharmacy.db")}"));

        // Регистрация сервисов
        builder.Services.AddSingleton<DatabaseService>();

        // Регистрация ViewModels
        builder.Services.AddTransient<ManufacturersViewModel>();
        builder.Services.AddTransient<ManufacturerDetailViewModel>();

        // Регистрация страниц
        builder.Services.AddTransient<ManufacturersPage>();
        builder.Services.AddTransient<ManufacturerDetailPage>();

        return builder.Build();
    }
}