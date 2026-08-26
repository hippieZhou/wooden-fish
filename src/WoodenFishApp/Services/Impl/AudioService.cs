// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.EntityFrameworkCore.Metadata.Internal;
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

    // 可选：多音效随机（更自然）
    private readonly List<Uri> _soundUris = new();
    private readonly List<MediaPlayer> _players = new();
    private readonly IPersistenceService _persistenceService;
    private readonly ILogger<AudioService> _logger;

    public double Volume { get; private set; } = 0.75;
    public bool IsMuted { get; private set; } = false;

    public AudioService(IPersistenceService persistenceService, ILogger<AudioService> logger)
    {
        _persistenceService = persistenceService;
        _logger = logger;
        // 默认音效路径
        _soundUris.Add(new Uri("ms-appx:///Assets/Sounds/mokugyo_hit.mp3"));
    }

    /// <summary>
    /// 异步初始化（推荐在 App 启动时调用）
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_isInitialized) return;

        Volume = await _persistenceService.GetVolumeAsync();
        IsMuted = await _persistenceService.GetIsMutedAsync();

        // 预创建并预加载播放器
        for (var i = 0; i < PoolSize; i++)
        {
            var player = new MediaPlayer
            {
                AudioCategory = MediaPlayerAudioCategory.SoundEffects,
                Volume = Volume,
                IsLoopingEnabled = false,
                IsMuted = IsMuted,
                // 预加载第一个音效（消除首次点击延迟）
                Source = MediaSource.CreateFromUri(_soundUris[0])
            };
            _players.Add(player);
        }

        _isInitialized = true;
        await Task.CompletedTask;
    }

    /// <summary>
    /// 添加多个音效（支持随机播放，更自然）
    /// </summary>
    public void AddSound(Uri soundUri)
    {
        if (soundUri != null && !_soundUris.Contains(soundUri))
        {
            _soundUris.Add(soundUri);
        }
    }

    /// <summary>
    /// 敲击播放（核心方法）
    /// </summary>
    /// <param name="intensity">强度 0.5~1.2，可影响音量</param>
    public void PlayKnock(double intensity = 1.0)
    {
        if (!_isInitialized || IsMuted || _players.Count == 0) return;

        var player = _players[_currentIndex];
        _currentIndex = (_currentIndex + 1) % _players.Count;

        // 随机选择音效（如果有多个）
        var uri = _soundUris.Count > 1
            ? _soundUris[Random.Shared.Next(_soundUris.Count)]
            : _soundUris[0];

        // 只有在需要切换音效时才重新设置 Source（减少开销）
        if (player.Source is MediaSource currentSource &&
            currentSource.Uri != uri)
        {
            player.Source = MediaSource.CreateFromUri(uri);
        }

        // 重置到开头并播放（支持重叠）
        player.PlaybackSession.Position = TimeSpan.Zero;

        // 根据敲击间隔做轻微动态调整（可选，更自然）
        var now = DateTime.Now;
        var intervalMs = (now - _lastPlayTime).TotalMilliseconds;
        _lastPlayTime = now;

        var finalVolume = Math.Clamp(Volume * intensity, 0.15, 1.0);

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

    /// <summary>
    /// 设置音量（0.0 ~ 1.0）
    /// </summary>
    public void SetVolume(double volume)
    {
        Volume = Math.Clamp(volume, 0.0, 1.0);
        foreach (var p in _players)
        {
            p.Volume = Volume;
        }
    }

    /// <summary>
    /// 静音 / 取消静音
    /// </summary>
    public void SetMute(bool mute)
    {
        IsMuted = mute;
        foreach (var p in _players)
        {
            p.IsMuted = mute;
        }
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
