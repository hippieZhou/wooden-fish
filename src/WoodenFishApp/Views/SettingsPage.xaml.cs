// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WoodenFishApp.ViewModels;

namespace WoodenFishApp.Views;

public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel
    {
        get;
    }

    public SettingsPage()
    {
        ViewModel = App.GetService<SettingsViewModel>();
        InitializeComponent();
    }

    private void OnThemeSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ViewModel.SwitchThemeCommand.Execute(e);
    }

    private void OnThemeLanguageChanged(object sender, SelectionChangedEventArgs e)
    {
        ViewModel.SwitchLanguageCommand.Execute(e);
    }
}
