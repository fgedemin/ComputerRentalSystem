using CRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRS.Core.Contexts.Configurations;

internal sealed class TransactionEntityTypeConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transaction");

        builder.HasKey(e => e.TransactionID)
            .HasName("PK_Transaction");

        builder.Property(e => e.StartTime)
            .HasColumnType("datetime")
            .IsRequired();

        builder.Property(e => e.EndTime)
            .HasColumnType("datetime");

        builder.Property(e => e.Remarks)
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.HasOne(e => e.Computer)
            .WithMany(c => c.Transactions)
            .HasForeignKey(e => e.ComputerID)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Transaction_Computer");

        builder.HasOne(e => e.Renter)
            .WithMany(r => r.Transactions)
            .HasForeignKey(e => e.RenterID)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Transaction_Renter");
    }
}