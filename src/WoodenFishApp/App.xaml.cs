// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.WinUI;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.Windows.AppLifecycle;
using Microsoft.Windows.AppNotifications;
using WoodenFishApp.Extensions;
using WoodenFishApp.Helpers;
using WoodenFishApp.Services;

namespace WoodenFishApp;

// To learn more about WinUI 3, see https://docs.microsoft.com/windows/apps/winui/winui3/.
public partial class App : Application
{
    // The .NET Generic Host provides dependency injection, configuration, logging, and other services.
    // https://docs.microsoft.com/dotnet/core/extensions/generic-host
    // https://docs.microsoft.com/dotnet/core/extensions/dependency-injection
    // https://docs.microsoft.com/dotnet/core/extensions/configuration
    // https://docs.microsoft.com/dotnet/core/extensions/logging
    // https://x.com/i/grok?conversation=2092431953194840234
    // https://chatgpt.com/c/6a9048f1-cd98-83ee-93d8-830c4a005d2e
    public IHost Host
    {
        get;
    }

    public static T GetService<T>()
        where T : class
    {
        if ((App.Current as App)!.Host.Services.GetService(typeof(T)) is not T service)
        {
            throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
        }

        return service;
    }

    public static MainWindow MainWindow { get; } = App.GetService<MainWindow>();

    public App()
    {
        InitializeComponent();
        DispatcherShutdownMode = DispatcherShutdownMode.OnExplicitShutdown;

        Host = Microsoft.Extensions.Hosting.Host.
        CreateDefaultBuilder().
        UseContentRoot(AppContext.BaseDirectory).
        ConfigureServices((context, services) => services.RegisterAll(context)).
        Build();

        SetupGlobalExceptionHandlers();
    }

    protected async override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var instance = AppInstance.FindOrRegisterForKey("WoodenFishApp");
        if (!instance.IsCurrent)
        {
            App.GetService<ILogger<App>>().LogInformation("Not main instance, redirecting.");

            var activatedArgs = AppInstance.GetCurrent().GetActivatedEventArgs();
            // Redirect to the existing instance
            await instance.RedirectActivationToAsync(activatedArgs);

            // Show a notification to the user that another instance is already running
            AppNotificationHelper.ShowNotification("AppDisplayName".GetLocalized(), "该应用程序的另一个实例已经在运行。");
            
            // Kill the current instance
            Current.Exit();
            return;
        }

        base.OnLaunched(args);

        AppNotificationManager.Default.NotificationInvoked += (sender, e) =>
        {
            App.GetService<ILogger<App>>().LogInformation("NotificationInvoked");
        };

        AppNotificationManager.Default.Register();

        await App.GetService<IActivationService>().ActivateAsync(args);
    }

    private void SetupGlobalExceptionHandlers()
    {
        AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
        {
            LogException("AppDomain.FirstChanceException", e.Exception);
        };

        // Handle exceptions from the current AppDomain (non-UI thread crashes)
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogException("AppDomain.UnhandledException", ex);
            }
        };

        // Handle exceptions from background tasks (Task.Run, async void, etc.)
        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            LogException("TaskScheduler.UnobservedTaskException", e.Exception);
            e.SetObserved();
        };

        // Handle exceptions from the UI thread
        UnhandledException += (sender, e) =>
        {
            LogException("Application.UnhandledException", e.Exception);
            e.Handled = true;
        };
    }

    private static void LogException(string source, Exception ex)
    {
        var message = $"[{source}] {ex?.GetType().Name}: {ex?.Message}";
        if (ex?.InnerException != null)
        {
            message += $"\nInner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}";
        }

        message += $"\nStack: {ex?.StackTrace}";

        GetService<ILogger<App>>().LogError(ex, message);
    }
}
