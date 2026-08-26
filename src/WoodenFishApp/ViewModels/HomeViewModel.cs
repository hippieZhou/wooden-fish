// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WoodenFishApp.Models;
using WoodenFishApp.Services;

namespace WoodenFishApp.ViewModels;

public partial class HomeViewModel : ObservableRecipient
{
    private readonly IPersistenceService _persistenceService;
    private readonly INavigationService _navigationService;
    public HomeViewModel(
        AppCountState countstate,
        IPersistenceService persistenceService,
        INavigationService navigationService)
    {
        CountState = countstate;

        _persistenceService = persistenceService;
        _navigationService = navigationService;
        IsActive = true;
    }

    // ==================== 计数相关 ====================
    public AppCountState CountState { get; private set; }

    // ==================== 经文相关 ====================

    [ObservableProperty]
    public partial string CurrentScripture { get; set; } = "心如木鱼，念念分明；万法皆空，即是自在。";

    [ObservableProperty]
    public partial bool IsScriptureVisible { get; set; } = true;

    // ==================== 命令 ====================

    [RelayCommand]
    private async Task Loaded(CancellationToken cancellationToken)
    {
        // 初始化数据
        await LoadDataAsync();
    }

    /// <summary>
    /// 敲击木鱼（核心命令）
    /// </summary>
    [RelayCommand]
    private async Task Knock(CancellationToken cancellationToken)
    {
        await CountState.KnockAsync(cancellationToken);
    }

    /// <summary>
    /// 重置本次计数
    /// </summary>
    [RelayCommand]
    private async Task ResetSessionAsync(CancellationToken cancellationToken)
    {
        await CountState.ResetSessionAsync(cancellationToken);
    }

    /// <summary>
    /// 导航到统计页
    /// </summary>
    [RelayCommand]
    private void NavigateToStatistics()
    {
        _navigationService.NavigateTo<StatisticsViewModel>();
    }

    /// <summary>
    /// 导航到设置页
    /// </summary>
    [RelayCommand]
    private void NavigateToSettings()
    {
        _navigationService.NavigateTo<SettingsViewModel>();
    }

    // ==================== 私有方法 ====================

    private async Task LoadDataAsync()
    {
        // 经文等设置
        IsScriptureVisible = await _persistenceService.GetIsScriptureVisibleAsync();
        CurrentScripture = await _persistenceService.GetCurrentScriptureAsync();
    }
}
