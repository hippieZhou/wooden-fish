// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.UI.Xaml.Controls;
using WoodenFishApp.ViewModels;

namespace WoodenFishApp.Views;

public sealed partial class StatisticsPage : Page
{
    public StatisticsViewModel ViewModel
    {
        get;
    }

    public StatisticsPage()
    {
        ViewModel = App.GetService<StatisticsViewModel>();
        InitializeComponent();
    }
}
