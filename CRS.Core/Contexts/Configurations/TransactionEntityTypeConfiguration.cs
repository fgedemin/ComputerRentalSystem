using CRS.Core.Configuration;
using CRS.Core.Entities;
using CRS.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRS.Core.Contexts.Configurations;

internal sealed class TransactionEntityTypeConfiguration(CrsDatabaseProvider provider) : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transaction");

        builder.HasKey(e => e.TransactionID)
            .HasName("PK_Transaction");

        builder.Property(e => e.StartTime)
            .MapToDateTime(provider)
            .IsRequired();

        builder.Property(e => e.EndTime)
            .MapToDateTime(provider);

        builder.Property(e => e.Remarks)
            .MapToVarChar(50);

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