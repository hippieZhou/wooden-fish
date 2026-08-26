// Copyright (c) hippieZhou. All rights reserved.

namespace WoodenFishApp.Services;

public interface IAudioService : IDisposable
{
    double Volume { get; }
    bool IsMuted { get; }

    void AddSound(Uri soundUri);
    Task InitializeAsync();
    void PlayKnock(double intensity = 1);
    void SetMute(bool mute);
    void SetVolume(double volume);
}
