using FinanceTracker.App.Pages;

namespace FinanceTracker.App;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        _services = services;
        InitializeComponent();
    }

    /// <summary>The size only matters on computers, where the window takes the shape of a phone.</summary>
    protected override Window CreateWindow(IActivationState? activationState) =>
        // The page only exists now because it uses the colors and styles that the constructor loads.
        new(_services.GetRequiredService<TransactionListPage>()) { Title = "Controle Financeiro", Width = 412, Height = 800 };
}
