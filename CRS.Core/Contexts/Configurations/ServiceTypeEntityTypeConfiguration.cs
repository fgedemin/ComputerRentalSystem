using CRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRS.Core.Contexts.Configurations;

internal sealed class ServiceTypeEntityTypeConfiguration : IEntityTypeConfiguration<ServiceType>
{
    public void Configure(EntityTypeBuilder<ServiceType> builder)
    {
        builder.ToTable("ServiceType");

        builder.HasKey(e => e.ServiceTypeID)
            .HasName("PK_ServiceType");

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);
    }
}