using Application.IRepositories;
using Infrastructure.Clients;
using Robots.Txt.Parser;

namespace Infrastructure.Repositories;

public class FileRepository : IFileRepository
{
    
    private readonly RobotsClient _robotsClient;

    public FileRepository()
    {
        _robotsClient = new RobotsClient(new HttpClient());
    }

    public async Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri)
    {
            
        IRobotsTxt robotsTxt = await _robotsClient.FetchRobotsTxtFile(uri);
        
        return robotsTxt;
        
    }
    
}