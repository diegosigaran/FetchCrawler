using Robots.Txt.Parser;
using Robots.Txt.Parser.Http;

namespace Infrastructure.Clients;

public class RobotsClient
{

    private readonly HttpClient _httpClient;
    private readonly RobotWebClient _robotWebClient;
    
    public RobotsClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _robotWebClient = new RobotWebClient(_httpClient);
    }
    
    public async Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri)
    {
        
        IRobotsTxt robotsTxt = await _robotWebClient.LoadRobotsTxtAsync(uri);
        
        /*
         * How are we handling different response types?
         *
         * Do we even need to handle it here?
         *
         * For now, we're working off the happy path.
         * 
         */

        return robotsTxt;

    }
    
    
    
}