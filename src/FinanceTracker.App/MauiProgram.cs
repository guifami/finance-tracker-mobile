using System.Globalization;
using FinanceTracker.App.Pages;
using FinanceTracker.App.Services;
using FinanceTracker.Core;
using FinanceTracker.Core.Screens;
using FinanceTracker.Core.Transactions;
using LiteDB;
using Microsoft.Maui.Platform.Linux.Hosting;

namespace FinanceTracker.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = Money.Culture;

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            // Does nothing on the phones, on Windows and on the Mac.
            .UseLinux()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "Regular");
                fonts.AddFont("OpenSans-Semibold.ttf", "Semibold");
            });

        builder.Services
            .AddSingleton(TimeProvider.System)
            .AddSingleton<ILiteDatabase>(_ => new LiteDatabase(Path.Combine(FileSystem.AppDataDirectory, "database.db")))
            .AddSingleton<ITransactionRepository, LiteDbTransactionRepository>()
            .AddSingleton<INavigator, ModalNavigator>()
            .AddSingleton<IDialogs, Dialogs>()
            .AddSingleton<TransactionListViewModel>()
            .AddSingleton<TransactionListPage>()
            .AddTransient<TransactionFormViewModel>();

        return builder.Build();
    }
}
