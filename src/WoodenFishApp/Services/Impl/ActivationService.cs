// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WoodenFishApp.Activation;
using WoodenFishApp.Core.DataAccess;
using WoodenFishApp.Models;
using WoodenFishApp.Settings;

namespace WoodenFishApp.Services.Impl;

public class ActivationService : IActivationService
{
    private readonly AppCountState _appCountState;
    private readonly ActivationHandler<LaunchActivatedEventArgs> _defaultHandler;
    private readonly IEnumerable<IActivationHandler> _activationHandlers;
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly IThemeSettings _themeSelectorService;
    private readonly ILanguageSettings _langSelectorService;
    private readonly ITrayIconSettings _trayIconEnableService;
    private readonly IPersistenceService _persistenceService;
    private readonly ILogger<ActivationService> _logger;

    public ActivationService(
        AppCountState appCountState,
        ActivationHandler<LaunchActivatedEventArgs> defaultHandler,
        IEnumerable<IActivationHandler> activationHandlers,
        IDbContextFactory<AppDbContext> dbContextFactory,
        IThemeSettings themeSelectorService,
        ILanguageSettings langSelectorService,
        ITrayIconSettings trayIconEnableService,
        IPersistenceService persistenceService,
        ILogger<ActivationService> logger)
    {
        _appCountState = appCountState;
        _defaultHandler = defaultHandler;
        _activationHandlers = activationHandlers;
        _dbContextFactory = dbContextFactory;
        _themeSelectorService = themeSelectorService;
        _langSelectorService = langSelectorService;
        _trayIconEnableService = trayIconEnableService;
        _persistenceService = persistenceService;
        _logger = logger;
    }

    public async Task ActivateAsync(object activationArgs)
    {
        // Execute tasks before activation.
        await InitializeAsync();

        // Set the MainWindow Content.
        if (App.MainWindow.Content == null)
        {
            App.MainWindow.Content = new Frame();
        }

        // Handle activation via ActivationHandlers.
        await HandleActivationAsync(activationArgs);

        // Activate the MainWindow.
        App.MainWindow.Activate();

        // Execute tasks after activation.
        await StartupAsync();
    }

    private async Task HandleActivationAsync(object activationArgs)
    {
        var activationHandler = _activationHandlers.FirstOrDefault(h => h.CanHandle(activationArgs));

        if (activationHandler != null)
        {
            await activationHandler.HandleAsync(activationArgs);
        }

        if (_defaultHandler.CanHandle(activationArgs))
        { 
            await _defaultHandler.HandleAsync(activationArgs);
        }
    }

    private async Task InitializeAsync()
    {
        await AppDbContextInitializer.InitializeAsync(_dbContextFactory);
        await _themeSelectorService.InitializeAsync();
        await _langSelectorService.InitializeAsync();
        await _trayIconEnableService.InitializeAsync();
        await _appCountState.InitializeAsync();
    }

    private async Task StartupAsync()
    {
        await _themeSelectorService.SetRequestedThemeAsync();
        await _langSelectorService.SetRequestedLanguageAsync();
        await _trayIconEnableService.SetRequestedEnabledAsync();

        var isMuted = await _persistenceService.GetIsMutedAsync();
        ElementSoundPlayer.State = isMuted ? ElementSoundPlayerState.Off : ElementSoundPlayerState.On;

        _logger.LogInformation("Application started");
    }
}
