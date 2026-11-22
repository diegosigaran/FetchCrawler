using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Entities;

/*
 *
 * Should we have a separate 
 * 
 */

public class RobotsPermission
{
    public long RecordNumber { get; set; }
    public Origin Origin { get; set; } = null!;
    public long OriginId { get; set; }
    public string Path { get; set; } = null!;
    public bool Allow { get; set; }
}

public class RobotPermissionConfiguration : IEntityTypeConfiguration<RobotsPermission> 
{

    public void Configure(EntityTypeBuilder<RobotsPermission> entityBuilder)
    {
        
        entityBuilder.HasKey(x => x.RecordNumber);

        entityBuilder.Property(x => x.RecordNumber).UseIdentityByDefaultColumn();

        entityBuilder.Property(x => x.Origin).HasColumnType("text");

        entityBuilder
            .HasOne(permission => permission.Origin)
            .WithMany()
            .HasForeignKey(permission => permission.OriginId);

    }
    
}