namespace Api.Routes.RobotsTxt;

public static class RobotsTxtGroup
{

    public static RouteGroupBuilder MapRobotsTxtEndpoints(this IEndpointRouteBuilder routeBuilder)
    {

        routeBuilder.MapGroup("robots-txt");

    }
    
    public static IResult GetRobotsTxt(string url)
    {
        
        
        
    }
    
}