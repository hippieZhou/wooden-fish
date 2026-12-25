// Copyright (c) hippieZhou. All rights reserved.

using WoodenFishApp.Helpers;
using WoodenFishApp.Services;

namespace WoodenFishApp.Settings.Impl;

public class TrayIconSettings : ITrayIconSettings
{
    private const string SettingsKey = "AppTrayIconEnabled";

    public bool Enabled { get; private set; }

    private readonly ILocalSettingsService _localSettingsService;

    public TrayIconSettings(ILocalSettingsService localSettingsService)
    {
        _localSettingsService = localSettingsService;
    }

    public async Task InitializeAsync()
    {
        Enabled = await LoadEnabledFromSettingsAsync();
    }

    public async Task SetEnabledAsync(bool value)
    {
        Enabled = value;

        await SetRequestedEnabledAsync();
        await SaveEnabledInSettingsAsync(Enabled);
    }

    private async Task<bool> LoadEnabledFromSettingsAsync()
    {
        return await _localSettingsService.ReadSettingAsync<bool>(SettingsKey);
    }

    public Task SetRequestedEnabledAsync()
    {
        if (Enabled)
        {
            TrayIconManager.Default.RequestShow();
        }
        else
        {
            TrayIconManager.Default.RequestHide();
        }

        return Task.CompletedTask;
    }

    private async Task SaveEnabledInSettingsAsync(bool enabled)
    {
        await _localSettingsService.SaveSettingAsync(SettingsKey, enabled);
    }
}
