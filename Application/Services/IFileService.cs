using Robots.Txt.Parser;

namespace Application.Services;

public interface IFileService
{
    Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri);
}