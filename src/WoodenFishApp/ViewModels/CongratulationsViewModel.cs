// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Controls;
using WoodenFishApp.Models;
using WoodenFishApp.Services;

namespace WoodenFishApp.ViewModels;

public partial class CongratulationsViewModel :
    ObservableRecipient,
    IRecipient<PropertyChangedMessage<int>>
{
    private readonly IPersistenceService _persistenceService;
    private readonly ILogger<CongratulationsViewModel> _logger;
    private ContentDialog _dialog;

    public CongratulationsViewModel(
        IPersistenceService persistenceService,
        ILogger<CongratulationsViewModel> logger)
    {
        _persistenceService = persistenceService;
        _logger = logger;

        IsActive = true;
    }

    [ObservableProperty]
    public partial int DailyGoal { get; set; }
    [ObservableProperty]
    public partial string Title { get; set; } = "功德圆满";
    [ObservableProperty]
    public partial string Message { get; set; } = "今日功德目标已完成";
    [ObservableProperty]
    public partial string Hint { get; set; } = "愿心所向，皆有回响";
    [ObservableProperty]
    public partial string MeritLabel { get; set; } = "功德";

    public async Task InitializeAsync(ContentDialog congratulationsDialog)
    {
        _dialog = congratulationsDialog;
        DailyGoal = await _persistenceService.GetDailyGoalAsync();
    }

    public void Receive(PropertyChangedMessage<int> message)
    {
        if (message.Sender.GetType() == typeof(AppCountState))
        {
            var _ = ShowCongratulationsAsync(message.OldValue, message.NewValue);
        }
    }

    private readonly SemaphoreSlim _dialogSemaphore = new(1, 1);
    private async Task ShowCongratulationsAsync(int oldValue, int newValue)
    {
        _logger.LogInformation("CongratulationsViewModel: Received TodayCount change. OldCount: {OldCount}, NewCount: {NewCount}, DailyGoal: {DailyGoal}", oldValue, newValue, DailyGoal);
        if (oldValue < DailyGoal && newValue == DailyGoal)
        {
            _logger.LogInformation("CongratulationsViewModel: Daily goal reached. Showing congratulations dialog.");
            await _dialogSemaphore.WaitAsync();
            try
            {
                var result = await _dialog.ShowAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error showing congratulations dialog.");
            }
            finally
            {
                _dialogSemaphore.Release();
            }
        }
    }
}