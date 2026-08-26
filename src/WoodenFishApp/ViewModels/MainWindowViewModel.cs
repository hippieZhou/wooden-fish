// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using WoodenFishApp.Services;
using WoodenFishApp.Services.Impl;

namespace WoodenFishApp.ViewModels;

public partial class MainWindowViewModel : ObservableRecipient
{
    private readonly IPersistenceService _persistenceService;
    private readonly INavigationService _navigationService;
    private readonly ILogger<MainWindowViewModel> _logger;

    public MainWindowViewModel(
        IPersistenceService persistenceService,
        INavigationService navigationService, 
        ILogger<MainWindowViewModel> logger)
    {
        _persistenceService = persistenceService;
        _navigationService = navigationService;
        _logger = logger;
        _navigationService.Navigated += OnNavigated;
    }

    [RelayCommand]
    private async Task Loaded()
    {
        var isAlwaysOnTop = await _persistenceService.GetIsAlwaysOnTopAsync();
        if (App.MainWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = isAlwaysOnTop;
        }
    }

    internal void Initialize(Frame navigationFrame)
    {
        _navigationService.Frame = navigationFrame;
    }

    private void OnNavigated(object sender, NavigationEventArgs e)
    {
        _logger.LogInformation("Navigated to {PageType}", e.SourcePageType);
    }

    [RelayCommand]
    private void OnBack()
    {
        _navigationService.GoBack();
    }
}
