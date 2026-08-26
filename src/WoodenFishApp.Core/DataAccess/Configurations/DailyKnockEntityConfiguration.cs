// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WoodenFishApp.Core.DataAccess.Entities;

namespace WoodenFishApp.Core.DataAccess.Configurations;

public class DailyKnockEntityConfiguration : BaseEntryConfiguration<DailyKnockEntity>
{
    public override void Configure(EntityTypeBuilder<DailyKnockEntity> builder)
    {
        base.Configure(builder);
        builder.ToTable(nameof(DailyKnockEntity));
        builder.HasIndex(x => x.Date).IsUnique();
        builder.Property(x => x.Date).IsRequired();
        builder.Property(x => x.Count).IsRequired().HasDefaultValue(0);
    }
}
