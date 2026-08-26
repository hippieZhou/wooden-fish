// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Mvvm.ComponentModel;
using WoodenFishApp.Services;

namespace WoodenFishApp.Models;

public partial class AppCountState : ObservableRecipient, IDisposable
{
    private readonly IAudioService _audioService;
    private readonly IStatisticsService _statisticsService;
    private readonly IPersistenceService _persistenceService;

    public AppCountState(
        IAudioService audioService,
        IStatisticsService statisticsService,
        IPersistenceService persistenceService)
    {
        _audioService = audioService;
        _statisticsService = statisticsService;
        _persistenceService = persistenceService;
    }

    [ObservableProperty]
    public partial int CurrentCount { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedRecipients]
    public partial int TodayCount { get; private set; }

    [ObservableProperty]
    public partial int TotalCount { get; private set; }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _audioService.InitializeAsync();

        // 本次：来自 AppSettings
        CurrentCount = await _persistenceService.GetCurrentCountAsync();

        // 今日 + 总计：来自 DailyKnockRecords
        TodayCount = await _statisticsService.GetTodayCountAsync();
        TotalCount = await _statisticsService.GetTotalCountAsync();
    }

    public async Task KnockAsync(CancellationToken cancellationToken = default)
    {
        // 1. 播放音效
        _audioService.PlayKnock();

        // 2. 本次计数 +1（会话级，可重置）
        CurrentCount++;

        // 3. 今日计数 +1（写入 DailyKnockRecords，唯一真实来源）
        TodayCount = await _statisticsService.IncrementTodayCountAsync();

        // 4. 总计 +1（先更新 UI，权威数据在数据库）
        TotalCount++;

        // 5. 只持久化“本次”计数
        await _persistenceService.SaveCurrentCountAsync(CurrentCount);
    }

    public async Task ResetSessionAsync(CancellationToken cancellationToken = default)
    {
        CurrentCount = 0;
        await _persistenceService.SaveCurrentCountAsync(0);
    }

    public void Dispose() => _audioService.Dispose();
}
