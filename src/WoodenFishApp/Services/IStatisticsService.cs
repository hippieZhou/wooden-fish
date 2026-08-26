// Copyright (c) hippieZhou. All rights reserved.

using WoodenFishApp.Core.DataAccess.Entities;
using WoodenFishApp.Models;

namespace WoodenFishApp.Services;

public interface IStatisticsService
{
    Task<int> GetAllTimeHighAsync();
    Task<int> GetCurrentStreakAsync();
    Task<List<DailyKnockEntity>> GetLast7DaysAsync();
    Task<int> GetTodayCountAsync();
    Task<int> GetTotalCountAsync();
    Task<int> GetWeekCountAsync();
    Task<int> IncrementTodayCountAsync();
    Task SaveDailyRecordAsync(DateOnly date, int count);
}
