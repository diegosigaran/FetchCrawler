using Application.IRepositories;
using Microsoft.Extensions.Configuration;
using Robots.Txt.Parser;

namespace Application.Services;

public interface IRobotsTxtService
{
    Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri);
    TimeSpan GetCrawlDelay (IRobotsTxt robotsTxt);
}

public class RobotsTxtService : IRobotsTxtService
{

    private readonly IFileRepository _fileRepository;
    private readonly IConfiguration _configuration;
    private readonly string _crawlerName;
    private readonly ProductToken _productToken;
    
    // IMPLEMENT: I could be using different instances of robots to hit a site.
    // I may want to provide the crawler name through the constructor.
    
    public RobotsTxtService(IFileRepository fileRepository, IConfiguration configuration)
    {
        
        _fileRepository = fileRepository;
        _configuration = configuration;
        _crawlerName = _configuration["Crawler:Configuration:AgentName"]!;
        _productToken = ProductToken.Parse(_crawlerName);

    }

    public bool IsAllowed(IRobotRuleChecker ruleChecker, Uri uri)
    {
        
        string path = uri.AbsolutePath;
        
        return ruleChecker.IsAllowed(path);
        
    }

    public IRobotRuleChecker GetRobotRuleChecker(IRobotsTxt robotsTxt)
    {
        
        if (robotsTxt.TryGetRules(_productToken, out IRobotRuleChecker robotRuleChecker))
        {
            return robotRuleChecker;
        }
        
        throw new Exception("Could not find robot rule checker for product token");
        
    }
    
    public TimeSpan GetCrawlDelay(IRobotsTxt robotsTxt)
    {

        if (robotsTxt.TryGetCrawlDelay(_productToken, out TimeSpan crawlDelay))
        {
            return crawlDelay;
        }
        
        throw new Exception("Could not find crawl delay for product token");
        
    }
    
    public async Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri)
    {
        
        IRobotsTxt robotsTxt = await _fileRepository.FetchRobotsTxtFile(uri);
        
        return robotsTxt;
        
    }
    
}