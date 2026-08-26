// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace WoodenFishApp.Services;

public interface INavigationService
{
    event NavigatedEventHandler Navigated;

    bool CanGoBack
    {
        get;
    }

    Frame? Frame
    {
        get; set;
    }

    bool NavigateTo(string pageKey, object? parameter = null, bool clearNavigation = false);
    bool NavigateTo<TViewModel>(object? parameter = null, bool clearNavigation = false) where TViewModel : ObservableObject;

    bool GoBack();
}
