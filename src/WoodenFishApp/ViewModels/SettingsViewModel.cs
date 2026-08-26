// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Common;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.AppLifecycle;
using Windows.ApplicationModel.Core;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;
using WoodenFishApp.Enums;
using WoodenFishApp.Helpers;
using WoodenFishApp.Services;
using WoodenFishApp.Settings;

namespace WoodenFishApp.ViewModels;

public partial class SettingsViewModel : ObservableRecipient
{
    private readonly IThemeSettings _themeSelectorService;
    private readonly ILanguageSettings _langSelectorService;
    private readonly ITrayIconSettings _trayIconEnabledService;
    private readonly IPersistenceService _persistenceService;
    private readonly ILogger<SettingsViewModel> _logger;

    public SettingsViewModel(
    IThemeSettings themeSelectorService,
    ILanguageSettings langSelectorService,
    ITrayIconSettings trayIconEnabledService,
    IPersistenceService persistenceService,
    ILogger<SettingsViewModel> logger)
    {
        _themeSelectorService = themeSelectorService;
        _langSelectorService = langSelectorService;
        _trayIconEnabledService = trayIconEnabledService;
        _persistenceService = persistenceService;
        _logger = logger;
    }

    [ObservableProperty]
    public partial ElementTheme ElementTheme
    {
        get;
        set;
    } = ElementTheme.Default;

    [ObservableProperty]
    public partial AppLanguage AppLanguage
    {
        get;
        set;
    } = AppLanguage.Default;

    [ObservableProperty]
    public partial bool TrayIconEnabled
    {
        get;
        set;
    }

    [ObservableProperty]
    public partial bool IsAlwaysOnTop
    {
        get;
        set;
    } = false;

    [ObservableProperty]
    public partial double Volume
    {
        get;
        set;
    } = 0D;

    [ObservableProperty]
    public partial bool IsMuted
    {
        get;
        set;
    } = true;

    [ObservableProperty]
    public partial bool IsScriptureVisible
    {
        get;
        set;
    } = false;

    [ObservableProperty]
    public partial string? CurrentScripture
    {
        get;
        set;
    }

    [ObservableProperty]
    public partial int DailyGoal
    {
        get;
        set;
    }

    [ObservableProperty]
    public partial string? VersionDescription
    {
        get;
        set;
    }

    [ObservableProperty]
    public partial string? WinAppSdkRuntimeDetails
    {
        get;
        set;
    }

    [ObservableProperty]
    public partial string? LogDetails
    {
        get;
        set;
    }

    [RelayCommand]
    private async Task OnLoaded()
    {
        ElementTheme = _themeSelectorService.Theme;
        AppLanguage = _langSelectorService.Language;

        TrayIconEnabled = _trayIconEnabledService.Enabled;
        IsAlwaysOnTop = await _persistenceService.GetIsAlwaysOnTopAsync();
        Volume = await _persistenceService.GetVolumeAsync();
        IsMuted = await _persistenceService.GetIsMutedAsync();
        IsScriptureVisible = await _persistenceService.GetIsScriptureVisibleAsync();
        CurrentScripture = await _persistenceService.GetCurrentScriptureAsync();
        DailyGoal = await _persistenceService.GetDailyGoalAsync();

        VersionDescription = RuntimeHelper.GetVersionDescription();

        WinAppSdkRuntimeDetails = RuntimeHelper.WinAppSdkRuntimeDetails;

        var loggerPath = RuntimeHelper.GetLogDirectory();
        var size = RuntimeHelper.GetLogDirectorySize(loggerPath);
        LogDetails = $"Total size: {Converters.ToFileSizeString(size)}";
    }

    [RelayCommand]
    private async Task OnSwitchTheme(SelectionChangedEventArgs e)
    {
        var selected = e.AddedItems.OfType<ComboBoxItem>().FirstOrDefault();
        var selectedTheme = selected is null ? ElementTheme.Default : (ElementTheme)selected.DataContext;
        if (ElementTheme == selectedTheme)
        {
            return;
        }

        ElementTheme = selectedTheme;
        await _themeSelectorService.SetThemeAsync(ElementTheme);
    }

    [RelayCommand]
    private async Task OnSwitchLanguage(SelectionChangedEventArgs e)
    {
        var selected = e.AddedItems.OfType<ComboBoxItem>().FirstOrDefault();
        var selectedLanguage = selected is null ? AppLanguage.Default : (AppLanguage)selected.DataContext;
        if (AppLanguage == selectedLanguage)
        {
            return;
        }

        AppLanguage = selectedLanguage;
        await _langSelectorService.SetLanguageAsync(AppLanguage);

        var dialog = new ContentDialog
        {
            XamlRoot = App.MainWindow.Content.XamlRoot,
            Title = "Language Changed",
            Content = "The application language has been changed. Please restart the app to apply the new language.",
            PrimaryButtonText = "Restart now",
            CloseButtonText = "Close"
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            var arguments = "restartFromApp";
            var failureReason = AppInstance.Restart(arguments);
            if (failureReason != AppRestartFailureReason.RestartPending)
            {
                _logger.LogError("Failed to restart the app. Reason: {FailureReason}", failureReason);
            }
        }
    }

    [RelayCommand]
    private async Task OnToggledTrayIcon(RoutedEventArgs args)
    {
        if (args.OriginalSource is ToggleSwitch toggle)
        {
            TrayIconEnabled = toggle.IsOn;
            await _trayIconEnabledService.SetEnabledAsync(TrayIconEnabled);
        }
    }

    partial void OnIsAlwaysOnTopChanged(bool value)
    {
        if (App.MainWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = IsAlwaysOnTop;
        }

        _ = _persistenceService.SetIsAlwaysOnTopAsync(IsAlwaysOnTop);
    }

    partial void OnVolumeChanged(double value)
    {
        _ = _persistenceService.SetVolumeAsync(value);
    }

    partial void OnIsMutedChanged(bool value)
    {
        _ = _persistenceService.SetIsMutedAsync(value);
    }

    partial void OnIsScriptureVisibleChanged(bool value)
    {
        _ = _persistenceService.SetIsScriptureVisibleAsync(value);
    }

    partial void OnCurrentScriptureChanged(string? value)
    {
        _ = _persistenceService.SetCurrentScriptureAsync(value ?? "");
    }

    partial void OnDailyGoalChanged(int value)
    {
        _ = _persistenceService.SetDailyGoalAsync(value);
    }

    [RelayCommand]
    private async Task OnOpenlogsAsync()
    {
        try
        {
            var loggerPath = RuntimeHelper.GetLogDirectory();
            await Launcher.LaunchFolderPathAsync(loggerPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open the log directory in File Explorer. Exception: {ExceptionMessage}", ex.Message);
        }
    }

    [RelayCommand]
    private void OntoCloneRepo(string link)
    {
        try
        {
            var package = new DataPackage();
            package.SetText(link);
            Clipboard.SetContent(package);
            _logger.LogInformation("Repository link copied to clipboard: {Link}", link);
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to copy the repository link to clipboard. Exception: {ExceptionMessage}", ex.Message);
        }
    }

    [RelayCommand]
    private async Task OnBugRequest(string link)
    {
        try
        {
            await Launcher.LaunchUriAsync(new Uri(link));
            _logger.LogInformation("Bug request page opened in default browser: {Link}", link);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to launch the bug request link. Exception: {ExceptionMessage}", ex.Message);
        }
    }
}
