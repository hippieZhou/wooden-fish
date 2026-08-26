// Copyright (c) hippieZhou. All rights reserved.

namespace WoodenFishApp.Settings;

public interface ITrayIconSettings
{
    bool Enabled { get; }
    Task InitializeAsync();
    Task SetEnabledAsync(bool value);
    Task SetRequestedEnabledAsync();
}
