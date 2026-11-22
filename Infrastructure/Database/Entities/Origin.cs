using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Entities;

/// <summary>
/// Represents scheme + hostname + port
/// </summary>
public class Origin
{
    public long RecordNumber { get; set; }
    public required string OriginUrl { get; set; } = null!;
    public DateTimeOffset FirstDiscoveredAt { get; set; } 
    public DateTimeOffset FirstVisitedAt { get; set; }
    public DateTimeOffset? LastVisitedAt { get; set; }
    public DateTimeOffset LastRobotsCheckedAt { get; set; }
    public DateTimeOffset NextEligibleVisitAt { get; set; }
}

public class OriginConfiguration : IEntityTypeConfiguration<Origin>
{

    public void Configure(EntityTypeBuilder<Origin> entityBuilder)
    {
        
        entityBuilder.HasKey(x => x.RecordNumber);
        
        entityBuilder.Property(x => x.RecordNumber).UseIdentityByDefaultColumn();

        entityBuilder.Property(e => e.FirstDiscoveredAt).HasColumnType("timestamptz");
        entityBuilder.Property(e => e.FirstVisitedAt).HasColumnType("timestamptz");
        entityBuilder.Property(e => e.LastVisitedAt).HasColumnType("timestamptz");
        entityBuilder.Property(e => e.LastRobotsCheckedAt).HasColumnType("timestamptz");
        entityBuilder.Property(e => e.NextEligibleVisitAt).HasColumnType("timestamptz");
        
        entityBuilder.HasIndex(e => e.OriginUrl)
            .IsUnique();
        
        
    }
    
}