// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.EntityFrameworkCore;

namespace WoodenFishApp.Core.DataAccess;

public static class AppDbContextInitializer
{
    public static async Task InitializeAsync(IDbContextFactory<AppDbContext> dbFactory)
    {
        using var dbContext = await dbFactory.CreateDbContextAsync();
        await dbContext.Database.EnsureCreatedAsync();
    }
}
