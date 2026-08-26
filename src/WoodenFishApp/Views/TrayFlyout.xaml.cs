// Copyright (c) hippieZhou. All rights reserved.

using DesktopFlyouts;
using Microsoft.UI.Xaml;
using WoodenFishApp.ViewModels;

namespace WoodenFishApp.Views;

public sealed partial class TrayFlyout : DesktopFlyout
{
    private readonly long _isOpenToken;

    public TrayFlyoutViewModel ViewModel { get; }
    public TrayFlyout()
    {
        ViewModel = App.GetService<TrayFlyoutViewModel>();
        InitializeComponent();

        UnregisterPropertyChangedCallback(IsOpenProperty, _isOpenToken);
        _isOpenToken = RegisterPropertyChangedCallback(IsOpenProperty, OnIsOpenPropertyChanged);
    }

    private void OnIsOpenPropertyChanged(DependencyObject sender, DependencyProperty dp)
    {
        var flyout = (DesktopFlyout)sender;
        var command = flyout.IsOpen ? ViewModel.LoadedCommand : ViewModel.UnloadedCommand;
        command.Execute(null);
    }
}
