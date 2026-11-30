using Application.IRepositories;
using Robots.Txt.Parser;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Services;

public interface IRobotsTxtService
{
    Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri);
    Task<List<string>> GetAllowedPaths(IRobotsTxt robotsTxt);
    Task<List<string>> GetDisallowedPaths(IRobotsTxt robotsTxt);
    Task GetCrawlDelay (IRobotsTxt robotsTxt);
}

public class RobotsTxtService : IRobotsTxtService
{

    private readonly IFileRepository _fileRepository;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private const string crawlerAgentName; // TODO: need to define crawler name

    public RobotsTxtService(IFileRepository fileRepository, IServiceScopeFactory serviceScopeFactory)
    {
        
        _fileRepository = fileRepository;
        _serviceScopeFactory = serviceScopeFactory;
       
        // TODO: Create service scope factory so we can use DI to get the crawler name defined in the project appsettings.json
        
    }

    public async Task GetCrawlDelay(IRobotsTxt robotsTxt)
    {
        
        using var serviceScope = _serviceScopeFactory.CreateScope();
        
        robotsTxt.TryGetCrawlDelay();
        
    }

    public async Task<List<string>> GetAllowedPaths(IRobotsTxt robotsTxt)
    {
        
        robotsTxt.TryGetRules() // TODO: After we get the name of the crawler from DI, we need to inject it here
        
    }

    public async Task<List<string>> GetDisallowedPaths(IRobotsTxt robotsTxt)
    {
        
        robotsTxt.TryGetRules() // TODO: After we get the name of the crawler from DI, we need to inject it here 
        
    }
    
    public async Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri)
    {
        
        IRobotsTxt robotsTxt = await _fileRepository.FetchRobotsTxtFile(uri);
        
        return robotsTxt;
        
    }
    
}