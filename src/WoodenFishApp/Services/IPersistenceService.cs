// Copyright (c) hippieZhou. All rights reserved.

namespace WoodenFishApp.Services;

public interface IPersistenceService
{
    Task<int> GetCurrentCountAsync();
    Task<string> GetCurrentScriptureAsync();
    Task<int> GetDailyGoalAsync();
    Task<bool> GetIsAlwaysOnTopAsync();
    Task<bool> GetIsMutedAsync();
    Task<bool> GetIsScriptureVisibleAsync();
    Task<double> GetVolumeAsync();
    Task SaveCurrentCountAsync(int current);
    Task SetCurrentScriptureAsync(string value);
    Task SetDailyGoalAsync(int value);
    Task SetIsAlwaysOnTopAsync(bool value);
    Task SetIsMutedAsync(bool value);
    Task SetIsScriptureVisibleAsync(bool value);
    Task SetVolumeAsync(double value);
}
