using Robots.Txt.Parser;

namespace Application.IRepositories;

public interface IFileRepository
{
    Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri);
}