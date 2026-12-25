// Copyright (c) hippieZhou. All rights reserved.

namespace WoodenFishApp.Services;

public interface IAudioService : IDisposable
{
    Task InitializeAsync();
    void PlayKnock();
}
