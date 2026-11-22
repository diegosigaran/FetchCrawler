using Application.IRepositories;
using Robots.Txt.Parser;

namespace Application.Services;

public interface IFileService
{
    Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri);
}

public class FileService : IFileService
{

    private readonly IFileRepository _fileRepository;
    
    public FileService(IFileRepository fileRepository)
    {
        _fileRepository = fileRepository;
    }

    public async Task<IRobotsTxt> FetchRobotsTxtFile(Uri uri)
    {
        
        IRobotsTxt robotsTxt = await _fileRepository.FetchRobotsTxtFile(uri);
        
        return robotsTxt;
        
    }
    
}