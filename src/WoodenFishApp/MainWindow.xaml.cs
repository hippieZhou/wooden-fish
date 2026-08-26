// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.UI.ViewManagement;
using WoodenFishApp.Extensions;
using WoodenFishApp.Services;
using WoodenFishApp.Settings;
using WoodenFishApp.ViewModels;

namespace WoodenFishApp;

public sealed partial class MainWindow : WindowEx
{
    private readonly UISettings settings;
    private readonly IDispatcher _dispatcher;

    public MainWindowViewModel ViewModel { get; }

    public MainWindow(MainWindowViewModel viewModel, IDispatcher dispatcher)
    {
        this.InitializeComponent();
        this.SetCustomTitleBar(AppTitleBar);

        // Theme change code picked from https://github.com/microsoft/WinUI-Gallery/pull/1239
        settings = new UISettings();
        settings.ColorValuesChanged += Settings_ColorValuesChanged;

        _dispatcher = dispatcher;
        ViewModel = viewModel;
        ViewModel.Initialize(NavigationFrame);

        // Apply the theme to caption buttons when the window is loaded and when the theme changes
        RootGrid.ActualThemeChanged += (_, _) => this.ApplySystemThemeToCaptionButtons(RootGrid.ActualTheme);

        AppWindow.Closing += OnAppWindowClosing;
        WindowStateChanged += OnWindowStateChanged;
        Closed += OnShellWindowClosed;
    }

    private void Settings_ColorValuesChanged(UISettings sender, object args)
    {
        _dispatcher.TryEnqueue(() =>
        {
            this.ApplySystemThemeToCaptionButtons(RootGrid.ActualTheme);
        });
    }

    private void RootGrid_Loaded(object sender, RoutedEventArgs e)
    {
        this.CenterOnScreen();
        this.ApplySystemThemeToCaptionButtons(RootGrid.ActualTheme);
        this.ViewModel.LoadedCommand.Execute(null);
    }

    private void OnAppWindowClosing(AppWindow sender, AppWindowClosingEventArgs args)
    {
        var trayIconSelector = App.GetService<ITrayIconSettings>();
        if (trayIconSelector.Enabled)
        {
            sender.Hide();
            args.Cancel = true;
        }
    }

    private void OnWindowStateChanged(object? sender, WindowState e)
    {
        var trayIconSelector = App.GetService<ITrayIconSettings>();
        if (trayIconSelector.Enabled)
        {
            AppWindow.IsShownInSwitchers = e != WindowState.Minimized;
        }
    }

    private async void OnShellWindowClosed(object sender, WindowEventArgs args)
    {
        AppWindow.Closing -= OnAppWindowClosing;
        WindowStateChanged -= OnWindowStateChanged;
        Closed -= OnShellWindowClosed;

        await (App.Current as App)!.Host.StopAsync();

        // workaround for app exit.
        App.Current.Exit();
    }
}
