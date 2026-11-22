using Infrastructure.Database;
using TestCommon.Containers;
using TestCommon.Fixtures;

namespace ExternalIntegrationTests.Infrastructure;

public class FileFetcherTests : IClassFixture<AppDbContainer>
{

    private readonly AppDbContext _db;
    
    public FileFetcherTests(AppDbContainer appDbContainer)
    {

        _db = new TestDatabase(appDbContainer).Database;

    }
    
    [Fact]
    public void TestGoogleRobots()
    {
        
        
        
    }
    
}