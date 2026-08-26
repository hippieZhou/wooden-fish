// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using WoodenFishApp.Models;
using WoodenFishApp.Services;
using WoodenFishApp.Settings;

namespace WoodenFishApp.ViewModels;

public partial class TrayFlyoutViewModel :  ObservableRecipient
{
    private readonly DispatcherTimer _timer;
    private readonly IThemeSettings _themeSettings;
    private readonly ILogger<TrayFlyoutViewModel> _logger;

    public TrayFlyoutViewModel(
        AppCountState countState,
        IThemeSettings themeSettings,
        ILogger<TrayFlyoutViewModel> logger)
    {
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _timer.Tick += (s, e) => KnockCommand.Execute(null);

        CountState = countState;
        _themeSettings = themeSettings;
        _logger = logger;
    }

    // ==================== 计数相关 ====================

    public AppCountState CountState { get; private set; }

    [ObservableProperty]
    public partial ElementTheme Theme { get; set; }

    [RelayCommand]
    private void Loaded()
    {
        Theme = _themeSettings.Theme;
    }

    [RelayCommand]
    private void Unloaded()
    {
    }

    [RelayCommand]
    private void Repeat(bool isRepeated)
    {
        if (!isRepeated)
        {
            _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }

    /// <summary>
    /// 敲击木鱼（核心命令）
    /// </summary>
    [RelayCommand]
    private async Task Knock(CancellationToken cancellationToken = default)
    {
        await CountState.KnockAsync(cancellationToken);
    }


    [RelayCommand]
    private void ActiveWindow()
    {
        try
        {
            App.MainWindow.Show();
            App.MainWindow.Activate();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to activate main window.");
        }
    }

    [RelayCommand]
    private void Exit()
    {
        App.Current.Exit();
    }
}
