using Microsoft.Maui.Platform.Linux;

namespace FinanceTracker.App;

public static class Program
{
    public static void Main(string[] args) => LinuxApplication.Run(MauiProgram.CreateMauiApp(), args);
}
