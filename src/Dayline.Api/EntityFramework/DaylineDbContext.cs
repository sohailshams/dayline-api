using Dayline.Api.Models;
using Dayline.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Dayline.Api.EntityFramework;

public class DaylineDbContext(DbContextOptions<DaylineDbContext> options) : DbContext(options)
{
    public DbSet<StoolLog> StoolLogs { get; set; }
    public DbSet<UrineLog> UrineLogs { get; set; }

    // Index on (UserId, OccurredAt): most queries are "this user's logs in a date range, sorted by time",
    // so Postgres can jump straight to the user's rows already in time order instead of scanning the table.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StoolLog>().HasIndex(x => new { x.UserId, x.OccurredAt });
        modelBuilder.Entity<UrineLog>().HasIndex(x => new { x.UserId, x.OccurredAt });
    }

    // Store these enums in the database as their names ("Mild", "PaleYellow") instead of numbers, so the data
    // is readable and reordering enum members can't corrupt it. API JSON is handled separately in Program.cs.
    // BristolStoolType is left as its number (1–7) so it can be sorted and averaged.
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Severity>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<UrineColor>().HaveConversion<string>().HaveMaxLength(20);
    }
}
