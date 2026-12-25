// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.Extensions.Logging;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace WoodenFishApp.Services.Impl;

/// <summary>
/// 木鱼音效服务（支持快速连敲重叠播放）
/// </summary>
public class AudioService : IAudioService
{
    // 建议 4~8，连敲越快可适当加大
    private const int PoolSize = 6;

    private int _currentIndex = 0;
    private bool _isInitialized = false;

    // 记录上次播放时间，用于轻微动态调整
    private DateTime _lastPlayTime = DateTime.MinValue;

    private readonly Uri _soundUri = new("ms-appx:///Assets/Sounds/mokugyo_hit.mp3");
    private readonly List<MediaPlayer> _players = new();
    private readonly IPersistenceService _persistenceService;
    private readonly ILogger<AudioService> _logger;

    private double _volume = 0.75;
    private bool _isMuted;

    public AudioService(IPersistenceService persistenceService, ILogger<AudioService> logger)
    {
        _persistenceService = persistenceService;
        _logger = logger;
    }

    /// <summary>
    /// 异步初始化（推荐在 App 启动时调用）
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_isInitialized) return;

        _volume = await _persistenceService.GetVolumeAsync();
        _isMuted = await _persistenceService.GetIsMutedAsync();

        // 预创建并预加载播放器
        for (var i = 0; i < PoolSize; i++)
        {
            var player = new MediaPlayer
            {
                AudioCategory = MediaPlayerAudioCategory.SoundEffects,
                Volume = _volume,
                IsLoopingEnabled = false,
                IsMuted = _isMuted,
                // 预加载音效（消除首次点击延迟）
                Source = MediaSource.CreateFromUri(_soundUri)
            };
            _players.Add(player);
        }

        _isInitialized = true;
    }

    /// <summary>
    /// 敲击播放（核心方法）
    /// </summary>
    public void PlayKnock()
    {
        if (!_isInitialized || _isMuted || _players.Count == 0) return;

        var player = _players[_currentIndex];
        _currentIndex = (_currentIndex + 1) % _players.Count;

        // 重置到开头并播放（支持重叠）
        player.PlaybackSession.Position = TimeSpan.Zero;

        // 根据敲击间隔做轻微动态调整（可选，更自然）
        var now = DateTime.Now;
        var intervalMs = (now - _lastPlayTime).TotalMilliseconds;
        _lastPlayTime = now;

        var finalVolume = Math.Clamp(_volume, 0.15, 1.0);

        // 极快连敲时稍微降低音量，避免刺耳
        if (intervalMs < 100)
        {
            finalVolume *= 0.82;
        }
        else if (intervalMs < 180)
        {
            finalVolume *= 0.92;
        }

        player.Volume = finalVolume;
        player.Play();
    }

    public void Dispose()
    {
        foreach (var player in _players)
        {
            try
            {
                player.Pause();
                player.Source = null;
                player.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while disposing MediaPlayer");
            }
        }
        _players.Clear();
        _isInitialized = false;
    }
}
