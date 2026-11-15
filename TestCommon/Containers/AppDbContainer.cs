using Testcontainers.PostgreSql;
using Xunit;

namespace TestCommon.Containers;

public class AppDbContainer : IAsyncLifetime
{

    public readonly PostgreSqlBuilder Builder;
    public PostgreSqlContainer Container { get; }

    public AppDbContainer()
    {

        Builder = new PostgreSqlBuilder("postgres:18");
        Container = Builder.Build();

    }

    public async Task InitializeAsync()
    {
        await Container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await Container.StopAsync();
    }

}