// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.Extensions.Logging;
using Microsoft.Windows.ApplicationModel.Resources;
using Microsoft.Windows.Globalization;
using Windows.System.UserProfile;
using WoodenFishApp.Enums;
using WoodenFishApp.Services;

namespace WoodenFishApp.Settings.Impl;

public class LanguageSettings : ILanguageSettings
{
    private const string SettingsKey = "AppLanguage";
    private readonly ILocalSettingsService _localSettingsService;
    private readonly ILogger<LanguageSettings> _logger;
    private readonly ResourceManager _resourceManager;
    private readonly ResourceContext _resourceContext;

    public AppLanguage Language
    {
        get; private set;
    } = AppLanguage.Default;

    public LanguageSettings(ILocalSettingsService localSettingsService, ILogger<LanguageSettings> logger)
    {
        _localSettingsService = localSettingsService;
        _logger = logger;

        _resourceManager = new();
        _resourceContext = _resourceManager.CreateResourceContext();
    }

    public async Task InitializeAsync()
    {
        var _ = await LoadLanguageFromSettingsAsync();
        Language = AppLanguage.Zh_CN;
        var appLangs = Windows.Globalization.ApplicationLanguages.Languages;

        _logger.LogInformation("Loaded language from settings: {Language}, Current application languages: {Languages}", Language, string.Join(", ", appLangs));
    }

    public async Task SetLanguageAsync(AppLanguage lang)
    {
        Language = lang;

        await SetRequestedLanguageAsync();
        await SaveLanguageInSettingsAsync(Language);
    }

    public Task SetRequestedLanguageAsync()
    {
        var code = GetLanguageCode(Language);
        if (Windows.Globalization.Language.IsWellFormed(code))
        {
            ApplicationLanguages.PrimaryLanguageOverride = code;
            _resourceContext.QualifierValues["Language"] = code;
        }
        else
        {
            _logger.LogError("Invalid language code: {Code}", code);
        }

        return Task.CompletedTask;
    }

    private async Task SaveLanguageInSettingsAsync(AppLanguage lang)
    {
        await _localSettingsService.SaveSettingAsync(SettingsKey, lang);
    }

    private async Task<AppLanguage> LoadLanguageFromSettingsAsync()
    {
        return await _localSettingsService.ReadSettingAsync<AppLanguage>(SettingsKey);
    }

    private static string GetLanguageCode(AppLanguage language)
    {
        var defaultLanguageCode = GlobalizationPreferences.Languages.FirstOrDefault() ?? "zh-Hans-CN";
        var fieldInfo = typeof(AppLanguage).GetField(language.ToString());
        if (fieldInfo == null) return defaultLanguageCode;

        var attribute = fieldInfo
            .GetCustomAttributes(typeof(AppLanguageDescriptionAttribute), false)
            .FirstOrDefault() as AppLanguageDescriptionAttribute;

        return attribute?.Code ?? defaultLanguageCode;
    }
}
