// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.UI.Xaml.Controls;
using WoodenFishApp.ViewModels;

namespace WoodenFishApp.Views;

public sealed partial class HomePage : Page
{
    public HomeViewModel ViewModel
    {
        get;
    }

    public CongratulationsViewModel Congratulations
    {
        get;
    }

    public HomePage()
    {
        ViewModel = App.GetService<HomeViewModel>();
        Congratulations = App.GetService<CongratulationsViewModel>();

        InitializeComponent();

        _ = Congratulations.InitializeAsync(CongratulationsDialog);
    }
}
