// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.EntityFrameworkCore;
using System.Globalization;
using WoodenFishApp.Core.DataAccess;
using WoodenFishApp.Core.DataAccess.Entities;

namespace WoodenFishApp.Services.Impl;

/// <summary>
/// 持久化服务 - 只负责会话计数 + 用户设置（AppSettings 表）
/// 今日/总计/历史统计全部由 StatisticsService 负责
/// </summary>
public class PersistenceService : IPersistenceService
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    private static class Keys
    {
        public const string CurrentCount = "CurrentCount";  // 本次会话
        public const string IsScriptureVisible = "IsScriptureVisible";
        public const string CurrentScripture = "CurrentScripture";
        public const string Volume = "Volume";
        public const string IsMuted = "IsMuted";
        public const string Theme = "Theme";   // Light / Dark / Default
        public const string IsAlwaysOnTop = "IsAlwaysOnTop";
        public const string DailyGoal = "DailyGoal";
    }

    public PersistenceService(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    // ==================== 本次会话计数 ====================

    public async Task<int> GetCurrentCountAsync()
        => await GetIntAsync(Keys.CurrentCount, 0);

    public async Task SaveCurrentCountAsync(int current)
        => await SetIntAsync(Keys.CurrentCount, current);

    // ==================== 经文相关 ====================

    public async Task<bool> GetIsScriptureVisibleAsync()
        => await GetBoolAsync(Keys.IsScriptureVisible, true);

    public async Task SetIsScriptureVisibleAsync(bool value)
        => await SetBoolAsync(Keys.IsScriptureVisible, value);

    public async Task<string> GetCurrentScriptureAsync()
        => await GetStringAsync(Keys.CurrentScripture)
           ?? "心如木鱼，念念分明；万法皆空，即是自在。";

    public async Task SetCurrentScriptureAsync(string value)
        => await SetStringAsync(Keys.CurrentScripture, value);

    // ==================== 声音相关 ====================

    public async Task<double> GetVolumeAsync()
        => await GetDoubleAsync(Keys.Volume, 0.75);

    public async Task SetVolumeAsync(double value)
        => await SetDoubleAsync(Keys.Volume, Math.Clamp(value, 0.0, 1.0));

    public async Task<bool> GetIsMutedAsync()
        => await GetBoolAsync(Keys.IsMuted, false);

    public async Task SetIsMutedAsync(bool value)
        => await SetBoolAsync(Keys.IsMuted, value);

    // ==================== 外观相关 ====================

    public async Task<string> GetThemeAsync()
        => await GetStringAsync(Keys.Theme) ?? "Default";

    public async Task SetThemeAsync(string theme)
        => await SetStringAsync(Keys.Theme, theme);

    public async Task<bool> GetIsAlwaysOnTopAsync()
        => await GetBoolAsync(Keys.IsAlwaysOnTop, false);

    public async Task SetIsAlwaysOnTopAsync(bool value)
        => await SetBoolAsync(Keys.IsAlwaysOnTop, value);

    // ==================== 每日目标 ====================

    public async Task<int> GetDailyGoalAsync()
        => await GetIntAsync(Keys.DailyGoal, 0);

    public async Task SetDailyGoalAsync(int value)
        => await SetIntAsync(Keys.DailyGoal, Math.Max(0, value));

    // ==================== 底层通用方法 ====================

    private async Task<string?> GetStringAsync(string key)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        var setting = await db.AppSettings.FindAsync(key);
        return setting?.Value;
    }

    private async Task SetStringAsync(string key, string? value)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        await SetValueAsync(db, key, value);
        await db.SaveChangesAsync();
    }

    private async Task SetValueAsync(AppDbContext db, string key, string? value)
    {
        var setting = await db.AppSettings.FindAsync(key);
        if (setting == null)
        {
            db.AppSettings.Add(new AppSettingEntity { Key = key, Value = value });
        }
        else
        {
            setting.Value = value;
        }
    }

    private async Task<int> GetIntAsync(string key, int defaultValue)
    {
        var value = await GetStringAsync(key);
        return int.TryParse(value, out var result) ? result : defaultValue;
    }

    private async Task SetIntAsync(string key, int value)
        => await SetStringAsync(key, value.ToString());

    private async Task<bool> GetBoolAsync(string key, bool defaultValue)
    {
        var value = await GetStringAsync(key);
        return bool.TryParse(value, out var result) ? result : defaultValue;
    }

    private async Task SetBoolAsync(string key, bool value)
        => await SetStringAsync(key, value.ToString());

    private async Task<double> GetDoubleAsync(string key, double defaultValue)
    {
        var value = await GetStringAsync(key);
        return double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
            ? result
            : defaultValue;
    }

    private async Task SetDoubleAsync(string key, double value)
        => await SetStringAsync(key, value.ToString(CultureInfo.InvariantCulture));
}
