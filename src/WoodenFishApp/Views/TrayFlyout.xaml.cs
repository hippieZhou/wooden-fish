// Copyright (c) hippieZhou. All rights reserved.

using DesktopFlyouts;
using Microsoft.UI.Xaml;
using WoodenFishApp.ViewModels;

namespace WoodenFishApp.Views;

public sealed partial class TrayFlyout : DesktopFlyout
{
    public TrayFlyoutViewModel ViewModel { get; }
    public TrayFlyout()
    {
        ViewModel = App.GetService<TrayFlyoutViewModel>();
        InitializeComponent();

        RegisterPropertyChangedCallback(IsOpenProperty, OnIsOpenPropertyChanged);
    }

    private void OnIsOpenPropertyChanged(DependencyObject sender, DependencyProperty dp)
    {
        if (sender is DesktopFlyout { IsOpen: true })
        {
            ViewModel.LoadedCommand.Execute(null);
        }
    }
}
