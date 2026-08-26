// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WoodenFishApp.Core.DataAccess;
using WoodenFishApp.Core.DataAccess.Entities;
using WoodenFishApp.Models;

namespace WoodenFishApp.Services.Impl;

/// <summary>
/// 统计服务 - 所有每日/历史计数的唯一数据源（DailyKnockRecords）
/// </summary>
public class StatisticsService : IStatisticsService
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public StatisticsService(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    /// <summary>
    /// 获取今日敲击次数
    /// </summary>
    public async Task<int> GetTodayCountAsync()
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        var today = DateOnly.FromDateTime(DateTime.Now);

        var record = await db.DailyKnockRecords.FirstOrDefaultAsync(x => x.Date == today);
        return record?.Count ?? 0;
    }

    /// <summary>
    /// 今日敲击 +1，并返回最新今日次数
    /// </summary>
    public async Task<int> IncrementTodayCountAsync()
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        var today = DateOnly.FromDateTime(DateTime.Now);

        var record = await db.DailyKnockRecords.FirstOrDefaultAsync(x => x.Date == today);
        if (record == null)
        {
            record = new DailyKnockEntity
            {
                Date = today,
                Count = 1
            };
            db.DailyKnockRecords.Add(record);
        }
        else
        {
            record.Count++;
        }

        await db.SaveChangesAsync();
        return record.Count;
    }

    /// <summary>
    /// 获取历史总敲击次数（SUM）
    /// </summary>
    public async Task<int> GetTotalCountAsync()
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        return await db.DailyKnockRecords.SumAsync(x => (int?)x.Count) ?? 0;
    }

    /// <summary>
    /// 获取最近 7 天数据（按日期升序，不足补 0）
    /// </summary>
    public async Task<List<DailyKnockEntity>> GetLast7DaysAsync()
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        var today = DateOnly.FromDateTime(DateTime.Now);
        var startDate = today.AddDays(-6);

        var records = await db.DailyKnockRecords
            .Where(x => x.Date >= startDate && x.Date <= today)
            .ToListAsync();

        var result = new List<DailyKnockEntity>();
        for (int i = 6; i >= 0; i--)
        {
            var date = today.AddDays(-i);
            var existing = records.FirstOrDefault(x => x.Date == date);

            result.Add(new DailyKnockEntity
            {
                Date = date,
                Count = existing?.Count ?? 0
            });
        }

        return result;
    }

    /// <summary>
    /// 获取本周敲击总数（最近7天求和）
    /// </summary>
    public async Task<int> GetWeekCountAsync()
    {
        var last7Days = await GetLast7DaysAsync();
        return last7Days.Sum(x => x.Count);
    }

    /// <summary>
    /// 获取当前连续打卡天数
    /// </summary>
    public async Task<int> GetCurrentStreakAsync()
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        var today = DateOnly.FromDateTime(DateTime.Now);

        int streak = 0;

        for (int i = 0; i < 365; i++)
        {
            var date = today.AddDays(-i);
            var record = await db.DailyKnockRecords.FirstOrDefaultAsync(x => x.Date == date);
            int count = record?.Count ?? 0;

            if (count > 0)
            {
                streak++;
            }
            else
            {
                // 今天为 0 时不中断（允许今天还没开始敲）
                if (i > 0) break;
            }
        }

        return streak;
    }

    /// <summary>
    /// 获取历史单日最高记录
    /// </summary>
    public async Task<int> GetAllTimeHighAsync()
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        return await db.DailyKnockRecords.MaxAsync(x => (int?)x.Count) ?? 0;
    }

    /// <summary>
    /// 手动保存/更新某日数据（跨天或修正时使用）
    /// </summary>
    public async Task SaveDailyRecordAsync(DateOnly date, int count)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();

        var record = await db.DailyKnockRecords.FirstOrDefaultAsync(x => x.Date == date);
        if (record == null)
        {
            db.DailyKnockRecords.Add(new DailyKnockEntity
            {
                Date = date,
                Count = count
            });
        }
        else
        {
            record.Count = count;
        }

        await db.SaveChangesAsync();
    }
}
