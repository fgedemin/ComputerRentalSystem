namespace CRS.Core.Configuration;

public sealed class CrsDatabaseOptions
{
    public const string SectionName = "Database";
    public CrsDatabaseProvider Provider { get; set; } = CrsDatabaseProvider.SQLite;
    public bool AutoMigrate { get; set; } = true;
}