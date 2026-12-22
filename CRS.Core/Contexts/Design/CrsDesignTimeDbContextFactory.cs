using CRS.Core.Contexts.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CRS.Core.Contexts.Design;

internal sealed class CrsDesignTimeDbContextFactory : IDesignTimeDbContextFactory<SqliteCrsDbContext>, IDesignTimeDbContextFactory<SqlServerCrsDbContext>
{
    public SqlServerCrsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SqlServerCrsDbContext>()
            .UseSqlServer(@"Server=localhost;Database=ComputerRentalSystem;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        return new(options);
    }

    SqliteCrsDbContext IDesignTimeDbContextFactory<SqliteCrsDbContext>.CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SqliteCrsDbContext>()
            .UseSqlite("Data Source=crs.db")
            .Options;

        return new(options);
    }
}
