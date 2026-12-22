using CRS.Core.Configuration;
using CRS.Core.Entities;
using CRS.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRS.Core.Contexts.Configurations;

internal sealed class ServiceEntityTypeConfiguration(CrsDatabaseProvider provider) : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Service");

        builder.HasKey(e => e.ServiceID)
            .HasName("PK_Service");

        builder.Property(e => e.ServiceDate)
            .MapToDateTime(provider)
            .HasDefaultValueSql(provider is CrsDatabaseProvider.SQLite ? "CURRENT_TIMESTAMP" : "getdate()")
            .IsRequired();

        builder.Property(e => e.PageCount)
            .IsRequired();

        builder.Property(e => e.CostPerPage)
            .MapToDecimal(provider, 4, 2)
            .IsRequired();

        builder.HasOne(e => e.ServiceType)
            .WithMany(st => st.Services)
            .HasForeignKey(e => e.ServiceTypeID)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Service_ServiceType");
    }
}