using CRS.Core.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace CRS.Core.Extensions;

internal static class PropertyBuilderExtensions
{
    public static PropertyBuilder<DateTime> MapToDateTime(this PropertyBuilder<DateTime> builder, CrsDatabaseProvider provider)
    {
        return builder.HasColumnType(provider is CrsDatabaseProvider.SQLite ? "TEXT" : "datetime");
    }

    public static PropertyBuilder<DateTime?> MapToDateTime(this PropertyBuilder<DateTime?> builder, CrsDatabaseProvider provider)
    {
        return builder.HasColumnType(provider is CrsDatabaseProvider.SQLite ? "TEXT" : "datetime");
    }

    public static PropertyBuilder<double> MapToFloat(this PropertyBuilder<double> builder, CrsDatabaseProvider provider)
    {
        return builder.HasColumnType(provider is CrsDatabaseProvider.SQLite ? "REAL" : "float");
    }

    public static PropertyBuilder<decimal> MapToDecimal(this PropertyBuilder<decimal> builder, CrsDatabaseProvider provider, int precision, int scale)
    {
        return builder.HasColumnType(provider is CrsDatabaseProvider.SQLite ? "TEXT" : $"decimal({precision}, {scale})");
    }

    public static PropertyBuilder<string> MapToVarChar(this PropertyBuilder<string> builder, int maxLength)
    {
        return builder.HasMaxLength(maxLength).IsUnicode(false);
    }
}
