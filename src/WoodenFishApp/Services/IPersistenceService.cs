// Copyright (c) hippieZhou. All rights reserved.

using System;
using System.Collections.Generic;
using System.Text;

namespace WoodenFishApp.Services;

public interface IPersistenceService
{
    Task<int> GetCurrentCountAsync();
    Task<string> GetCurrentScriptureAsync();
    Task<int> GetDailyGoalAsync();
    Task<bool> GetIsAlwaysOnTopAsync();
    Task<bool> GetIsMutedAsync();
    Task<bool> GetIsScriptureVisibleAsync();
    Task<string> GetThemeAsync();
    Task<double> GetVolumeAsync();
    Task SaveCurrentCountAsync(int current);
    Task SetCurrentScriptureAsync(string value);
    Task SetDailyGoalAsync(int value);
    Task SetIsAlwaysOnTopAsync(bool value);
    Task SetIsMutedAsync(bool value);
    Task SetIsScriptureVisibleAsync(bool value);
    Task SetThemeAsync(string theme);
    Task SetVolumeAsync(double value);
}
