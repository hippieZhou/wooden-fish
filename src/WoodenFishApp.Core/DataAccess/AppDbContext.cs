using Microsoft.EntityFrameworkCore;
using WoodenFishApp.Core.DataAccess.Entities;

namespace WoodenFishApp.Core.DataAccess;

public sealed class AppDbContext : DbContext
{
    public DbSet<DailyKnockEntity> DailyKnockRecords { get; set; } = null!;
    public DbSet<AppSettingEntity> AppSettings { get; set; } = null!;
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public async Task<int> GetTodayCount()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var todayRecord = await DailyKnockRecords.AsNoTracking().FirstOrDefaultAsync(x => x.Date == today);
        return todayRecord?.Count ?? 0;
    }
}
