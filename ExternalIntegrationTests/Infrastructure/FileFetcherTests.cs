using Infrastructure.Database;
using TestCommon.Containers;
using TestCommon.Database;

namespace ExternalIntegrationTests.Infrastructure;

public class FileFetcherTests : IClassFixture<AppDbContainer>
{

    private readonly AppDbContext _db;
    
    public FileFetcherTests(AppDbContainer appDbContainer)
    {

        _db = new TestDatabase(appDbContainer).DbContext;

    }
    
    [Fact]
    public void TestGoogleRobots()
    {
        
        
        
    }
    
}