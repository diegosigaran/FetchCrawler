using Common.Enums;

namespace Infrastructure.Database.Entities;

/// <summary>
/// Stores configured crawl restrictions and permissions. 
/// </summary>
public class Policy
{
    public int RecordNumber { get; set; }
    public ApprovalStatus Status { get; set; }
}