using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Entities;

/// <summary>
/// Represents an individual discovered URL
/// </summary>
public class Url
{
    public long RecordNumber { get; set; }
    public Origin Origin { get; set; } = null!;
    public long OriginId { get; set; }
    public string UrlString { get; set; } = null!;
    public DateTimeOffset DiscoveredAt { get; set; }
    public DateTimeOffset? LastFetchedAt { get; set; }
    public DateTimeOffset? NextFetchAt { get; set; }
}

public class UrlConfiguration : IEntityTypeConfiguration<Url>
{

    public void Configure(EntityTypeBuilder<Url> entityBuilder)
    {
        
        entityBuilder.HasKey(x => x.RecordNumber);
        
        entityBuilder.Property(x => x.RecordNumber).UseIdentityByDefaultColumn();

        entityBuilder.Property(e => e.UrlString)
            .HasColumnType("text");
        
        entityBuilder.Property(e => e.DiscoveredAt).HasColumnType("timestamptz"); 
        entityBuilder.Property(e => e.LastFetchedAt).HasColumnType("timestamptz"); 
        entityBuilder.Property(e => e.NextFetchAt).HasColumnType("timestamptz");
        
    }
    
}