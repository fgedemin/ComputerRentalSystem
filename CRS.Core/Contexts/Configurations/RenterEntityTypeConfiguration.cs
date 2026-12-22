using CRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRS.Core.Contexts.Configurations;

internal sealed class RenterEntityTypeConfiguration : IEntityTypeConfiguration<Renter>
{
    public void Configure(EntityTypeBuilder<Renter> builder)
    {
        builder.ToTable("Renter");

        builder.HasKey(e => e.RenterID)
            .HasName("PK_UserType");

        builder.Property(e => e.RenterType)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(e => e.Discount)
            .HasColumnType("float")
            .IsRequired();
    }
}