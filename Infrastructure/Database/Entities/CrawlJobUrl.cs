namespace Infrastructure.Database.Entities;

/// <summary>
/// Associates a known URL with individual crawl jobs.
///
/// This is critical if multiple jobs share one global url registry. It is not needed for a single-job crawler.
/// 
/// </summary>
public class CrawlJobUrl
{
    
}