using Microsoft.EntityFrameworkCore;

namespace UpCheck;

public class Site
{
    public int Id { get; set; }
    public required string Url { get; set; }
    public bool? IsUp { get; set; }
    public List<Check> Checks { get; set; } = [];
}

public class Check
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public DateTime CheckedAt { get; set; }
    public bool IsUp { get; set; }
    public int? StatusCode { get; set; }
    public string? Reason { get; set; }
    public long LatencyMs { get; set; }
}

public class Db(DbContextOptions<Db> options) : DbContext(options)
{
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<Check> Checks => Set<Check>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<Site>().HasIndex(s => s.Url).IsUnique();
}
