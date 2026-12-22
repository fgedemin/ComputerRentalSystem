using CRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRS.Core.Contexts.Configurations;

internal sealed class ComputerEntityTypeConfiguration : IEntityTypeConfiguration<Computer>
{
    public void Configure(EntityTypeBuilder<Computer> builder)
    {
        builder.ToTable("Computer");

        builder.HasKey(e => e.ComputerID)
            .HasName("PK_Computer");

        builder.Property(e => e.ComputerName)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(e => e.IsAvailable)
            .IsRequired();

        builder.Property(e => e.Remarks)
            .HasMaxLength(50)
            .IsUnicode(false);
    }
}