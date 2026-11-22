using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using TestCommon.Containers;

namespace TestCommon.Database;

public class TestDatabase
{

    private AppDbContainer _dbContainer;
    public AppDbContext DbContext;

    public TestDatabase(AppDbContainer dbContainer)
    {
        
        // TODO: Figure out the correct order of initialization. 
        _dbContainer = dbContainer;
        
        string connectionString = _dbContainer.Container.GetConnectionString();
        
        DbContextOptionsBuilder<AppDbContext> optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        optionsBuilder.UseNpgsql(connectionString);
        
        DbContextOptions<AppDbContext> options = optionsBuilder.Options;
        
        DbContext = new AppDbContext(options);
        
        DbContext.Database.EnsureCreatedAsync();
        DbContext.Database.MigrateAsync();
        
    }

    ~TestDatabase()
    { 
        DbContext.DisposeAsync();
    }

}