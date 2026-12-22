using CRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRS.Core.Contexts.Configurations;

internal sealed class ServiceEntityTypeConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Service");

        builder.HasKey(e => e.ServiceID)
            .HasName("PK_Service");

        builder.Property(e => e.ServiceDate)
            .HasColumnType("datetime")
            .HasDefaultValueSql("getdate()")
            .IsRequired();

        builder.Property(e => e.PageCount)
            .IsRequired();

        builder.Property(e => e.CostPerPage)
            .HasColumnType("decimal(4, 2)")
            .IsRequired();

        builder.HasOne(e => e.ServiceType)
            .WithMany(st => st.Services)
            .HasForeignKey(e => e.ServiceTypeID)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Service_ServiceType");
    }
}