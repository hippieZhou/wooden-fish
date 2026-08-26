using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WoodenFishApp.Core.DataAccess.Entities;

namespace WoodenFishApp.Core.DataAccess.Configurations;

public abstract class BaseEntryConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntry
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .IsRequired();

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.HasIndex(b => b.CreatedAt);
    }
}
