// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using WoodenFishApp.Services;

namespace WoodenFishApp.ViewModels;

public partial class StatisticsViewModel : ObservableRecipient
{
    private readonly IStatisticsService _statisticsService;

    public StatisticsViewModel(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    // ==================== 顶部四个数据卡片 ====================

    [ObservableProperty]
    public partial int TodayCount { get; set; }

    [ObservableProperty]
    public partial int WeekCount { get; set; }

    [ObservableProperty]
    public partial int StreakDays { get; set; }

    [ObservableProperty]
    public partial int AllTimeHigh { get; set; }

    // ==================== LiveCharts2 柱状图 ====================

    public ObservableCollection<string> WeekLabels { get; set; } =
        ["一", "二", "三", "四", "五", "六", "日"];

    public ObservableCollection<double> WeekValues { get; set; } =
        [0, 0, 0, 0, 0, 0, 0];

    // ==================== 命令 ====================

    [RelayCommand]
    private async Task Loaded()
    {
        await LoadDataAsync();
    }

    // ==================== 私有方法 ====================

    private async Task LoadDataAsync()
    {
        // 1. 今日
        TodayCount = await _statisticsService.GetTodayCountAsync();

        // 2. 本周 & 近7天数据
        var last7Days = await _statisticsService.GetLast7DaysAsync();
        WeekCount = last7Days.Sum(x => x.Count);

        // 更新柱状图数据
        var values = last7Days.Select(x => (double)x.Count).ToArray();
        for (var i = 0; i < values.Length; i++)
        {
            WeekValues[i] = values[i];
        }

        // 更新日期标签（可选：显示真实日期）
        var labels = last7Days.Select(x => x.Date.ToString("MM/dd")).ToArray();
        for (var i = 0; i < labels.Length; i++)
        {
            WeekLabels[i] = labels[i];
        }

        // 3. 连续天数
        StreakDays = await _statisticsService.GetCurrentStreakAsync();

        // 4. 历史最高
        AllTimeHigh = await _statisticsService.GetAllTimeHighAsync();
    }
}
