// Copyright (c) hippieZhou. All rights reserved.

namespace WoodenFishApp.Services;

public interface INavigationAware
{
    void OnNavigatedTo(object parameter);

    void OnNavigatedFrom();
}
