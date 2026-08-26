// Copyright (c) hippieZhou. All rights reserved.

using WoodenFishApp.Enums;

namespace WoodenFishApp.Settings;

public interface ILanguageSettings
{
    AppLanguage Language
    {
        get;
    }
    Task InitializeAsync();
    Task SetRequestedLanguageAsync();
    Task SetLanguageAsync(AppLanguage lang);
}
