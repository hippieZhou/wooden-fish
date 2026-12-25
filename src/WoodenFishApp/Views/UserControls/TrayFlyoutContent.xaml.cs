// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.UI.Xaml.Controls;
using WoodenFishApp.ViewModels;

namespace WoodenFishApp.Views.UserControls;

public sealed partial class TrayFlyoutContent : UserControl
{
    public TrayFlyoutViewModel ViewModel { get; }

    public TrayFlyoutContent()
    {
        ViewModel = App.GetService<TrayFlyoutViewModel>();
        InitializeComponent();
    }
}
