using CRS.Core.Configuration;
using CRS.Core.Entities;
using CRS.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRS.Core.Contexts.Configurations;

internal sealed class RenterEntityTypeConfiguration(CrsDatabaseProvider provider) : IEntityTypeConfiguration<Renter>
{
    public void Configure(EntityTypeBuilder<Renter> builder)
    {
        builder.ToTable("Renter");

        builder.HasKey(e => e.RenterID)
            .HasName("PK_UserType");

        builder.Property(e => e.RenterType)
            .IsRequired()
            .MapToVarChar(50);

        builder.Property(e => e.Discount)
            .MapToFloat(provider)
            .IsRequired();
    }
}