using CRS.Core.Configuration;
using Microsoft.EntityFrameworkCore;

namespace CRS.Core.Contexts.Providers;

public sealed class SqlServerCrsDbContext(DbContextOptions<SqlServerCrsDbContext> options) : ComputerRentalSystemEntities(options, CrsDatabaseProvider.MSSQL);