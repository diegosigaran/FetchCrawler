using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using TestCommon.Containers;

namespace TestCommon.Fixtures;

public class TestDatabase
{

    private AppDbContainer _dbContainer;
    public AppDbContext Database;

    public TestDatabase(AppDbContainer dbContainer)
    {
        
        // TODO: Figure out the correct order of initialization. 
        _dbContainer = dbContainer;
        
        string connectionString = _dbContainer.Container.GetConnectionString();
        
        DbContextOptionsBuilder<AppDbContext> optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        optionsBuilder.UseNpgsql(connectionString);
        
        DbContextOptions<AppDbContext> options = optionsBuilder.Options;
        
        Database = new AppDbContext(options);
        
    }

    ~TestDatabase()
    { 
        Database.DisposeAsync();
    }

}