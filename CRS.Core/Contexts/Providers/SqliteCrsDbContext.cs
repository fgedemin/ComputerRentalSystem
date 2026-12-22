using CRS.Core.Configuration;
using Microsoft.EntityFrameworkCore;

namespace CRS.Core.Contexts.Providers;

public sealed class SqliteCrsDbContext(DbContextOptions<SqliteCrsDbContext> options) : ComputerRentalSystemEntities(options, CrsDatabaseProvider.SQLite);