// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;
using Serilog.Events;
using WoodenFishApp.Activation;
using WoodenFishApp.Core.DataAccess;
using WoodenFishApp.Core.DataAccess.Interceptors;
using WoodenFishApp.Core.Services;
using WoodenFishApp.Core.Services.Impl;
using WoodenFishApp.Helpers;
using WoodenFishApp.Models;
using WoodenFishApp.Options;
using WoodenFishApp.Services;
using WoodenFishApp.Services.Impl;
using WoodenFishApp.Settings;
using WoodenFishApp.Settings.Impl;
using WoodenFishApp.ViewModels;
using WoodenFishApp.Views;

namespace WoodenFishApp.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterAll(
        this IServiceCollection services,
        HostBuilderContext context)
    {
        #region Activation Handlers
        services.AddTransient<ActivationHandler<LaunchActivatedEventArgs>, DefaultActivationHandler>();
        #endregion

        #region Services
        services.AddSingleton<IDispatcher, Dispatcher>(sp => new Dispatcher(DispatcherQueue.GetForCurrentThread()));
        services.AddSingleton<IActivationService, ActivationService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IAudioService, AudioService>();
        services.AddSingleton<IPersistenceService, PersistenceService>();
        services.AddSingleton<IStatisticsService, StatisticsService>();
        #endregion

        #region MVVM
        // Main Window
        services.AddSingleton<MainWindow>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<TrayFlyoutViewModel>();
        services.AddSingleton<CongratulationsViewModel>();

        // Views and ViewModels
        services.ConfigureMVVM<HomeViewModel, HomePage>();
        services.ConfigureMVVM<StatisticsViewModel, StatisticsPage>();
        services.ConfigureMVVM<SettingsViewModel, SettingsPage>();
        #endregion

        // Model State
        services.AddSingleton<AppCountState>();

        services.AddSerilog();
        services.AddDatabase();
        services.AddSettings();
        services.AddConfigurations();

        return services;
    }

    private static IServiceCollection ConfigureMVVM<TViewModel, TPage>(
        this IServiceCollection services)
        where TViewModel : ObservableObject
        where TPage : Page
    {
        services.AddTransient<TViewModel>();
        services.AddTransient<TPage>();
        services.Configure<PageMappingOptions>(opts => opts.Configure<TViewModel, TPage>());
        return services;
    }


    private static IServiceCollection AddSerilog(this IServiceCollection services)
    {
        var loggerPath = RuntimeHelper.GetLogDirectory();
        
        // Create a logger with current date.
        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("SourceContext", "WoodenFishApp")
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .WriteTo.File(
                    path: Path.Combine(loggerPath, $"log-{DateTimeOffset.Now:yyyy-MM-dd}.txt"),
                    restrictedToMinimumLevel: LogEventLevel.Information,
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "[{Timestamp:yyyy/MM/dd HH:mm:ss.fff} {Level:u3}] ({SourceContext}) {Message:lj}{NewLine}{Exception}")
            .WriteTo.Debug(
                    outputTemplate: "[{Timestamp:yyyy/MM/dd HH:mm:ss.fff} {Level:u3}] ({SourceContext}) {Message:lj}{NewLine}{Exception}",
                    restrictedToMinimumLevel: LogEventLevel.Debug)
            .CreateLogger();

        services.AddLogging(b =>
        {
            b.ClearProviders();
            b.AddSerilog(Log.Logger, dispose: true);
        });
        return services;
    }

    private static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<IDbConnectionInterceptor, SqliteJournalModeSettingInterceptor>();
        services.AddPooledDbContextFactory<AppDbContext>((sp, options) =>
        {
            var localFolder = RuntimeHelper.GetAppDirectory();
            var dbFile = Path.Combine(localFolder, "data.db");

            var migrationsAssemblyName = typeof(AppDbContext).Assembly.GetName().Name;
            options.UseSqlite($"Data Source={dbFile}", db => db.MigrationsAssembly(migrationsAssemblyName));

            using var scope = sp.CreateScope();
            options.AddInterceptors(scope.ServiceProvider.GetServices<ISaveChangesInterceptor>());
            options.AddInterceptors(scope.ServiceProvider.GetServices<IDbConnectionInterceptor>());
        });
        return services;
    }

    private static IServiceCollection AddSettings(this IServiceCollection services)
    {
        services.AddSingleton<IFileService, FileService>();
        services.AddSingleton<ILocalSettingsService, LocalSettingsService>();
        services.AddSingleton<IThemeSettings, ThemeSettings>();
        services.AddSingleton<ILanguageSettings, LanguageSettings>();
        services.AddSingleton<ITrayIconSettings, TrayIconSettings>();
        return services;
    }

    private static IServiceCollection AddConfigurations(this IServiceCollection services)
    {
        services.AddSingleton<IValidateOptions<LocalSettingsOptions>, LocalSettingsValidation>();
        services.AddOptionsWithValidateOnStart<LocalSettingsOptions>()
            .BindConfiguration(nameof(LocalSettingsOptions));
        return services;
    }
}
