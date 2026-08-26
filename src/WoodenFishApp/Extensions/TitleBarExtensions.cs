// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.WinUI;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using System.Diagnostics;
using Windows.UI;

namespace WoodenFishApp.Extensions;

public static class TitleBarExtensions
{
    // workaround as AppWindow TitleBar doesn't update caption button colors correctly when changed while app is running
    // https://task.ms/44172495
    public static void ApplySystemThemeToCaptionButtons(this Window window, ElementTheme currentTheme)
    {
        if (window.AppWindow != null)
        {
            var foregroundColor = currentTheme == ElementTheme.Dark ? Colors.White : Colors.Black;
            window.AppWindow.TitleBar.ButtonForegroundColor = foregroundColor;
            window.AppWindow.TitleBar.ButtonHoverForegroundColor = foregroundColor;

            var backgroundHoverColor = currentTheme == ElementTheme.Dark ? Color.FromArgb(24, 255, 255, 255) : Color.FromArgb(24, 0, 0, 0);
            window.AppWindow.TitleBar.ButtonHoverBackgroundColor = backgroundHoverColor;
        }
    }

    public static void SetCustomTitleBar(this WindowEx window, Microsoft.UI.Xaml.Controls.TitleBar titleBar)
    {
        window.ExtendsContentIntoTitleBar = true;
        window.SetTitleBar(titleBar);
        window.AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
        window.AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico"));
        window.AppWindow.SetTaskbarIcon(Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico"));

        window.Title = "AppDisplayName".GetLocalized() ?? Windows.ApplicationModel.Package.Current.DisplayName;
        titleBar.Title = "AppDisplayName".GetLocalized() ?? Windows.ApplicationModel.Package.Current.DisplayName;
        titleBar.Subtitle = "AppDescription".GetLocalized() ?? Windows.ApplicationModel.Package.Current.Description;
    }
}
