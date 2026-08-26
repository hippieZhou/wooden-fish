// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.UI.Xaml;

namespace WoodenFishApp.Settings;

public interface IThemeSettings
{
    ElementTheme Theme
    {
        get;
    }

    Task InitializeAsync();

    Task SetThemeAsync(ElementTheme theme);

    Task SetRequestedThemeAsync();
}
