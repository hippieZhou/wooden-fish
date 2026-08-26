using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WoodenFishApp.Core.DataAccess;

/// <summary>
/// Design-time factory for <c>dotnet ef</c> migrations (not used at runtime).
/// dotnet tool install/update --global dotnet-ef
/// From the solution folder: dotnet ef migrations add InitialCreate -p WoodenFishApp.Core -s WoodenFishApp -o DataAccess/Migrations
/// dotnet ef database update -p WoodenFishApp.Core -s WoodenFishApp
/// dotnet ef migrations add InitialCreate -o DataAccess/Migrations
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite("Data Source=data.db");
        return new AppDbContext(optionsBuilder.Options);
    }
}
