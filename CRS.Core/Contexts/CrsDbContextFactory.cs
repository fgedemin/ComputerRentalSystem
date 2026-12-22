using CRS.Core.Configuration;
using CRS.Core.Contexts.Providers;
using Microsoft.EntityFrameworkCore;
using System;

namespace CRS.Core.Contexts;

public static class CrsDbContextFactory
{
    public static ComputerRentalSystemEntities Create(CrsDatabaseProvider provider, string connectionString)
    {
        return provider switch
        {
            CrsDatabaseProvider.SQLite => new SqliteCrsDbContext(new DbContextOptionsBuilder<SqliteCrsDbContext>().UseSqlite(connectionString).Options),
            CrsDatabaseProvider.MSSQL => new SqlServerCrsDbContext(new DbContextOptionsBuilder<SqlServerCrsDbContext>().UseSqlServer(connectionString).Options),
            _ => throw new NotSupportedException($"Unsupported database provider: '{provider}'.")
        };
    }
}