using Xunit;

namespace ProvaTecnica.IntegrationTests;

public abstract class IntegrationTestBase : IAsyncLifetime
{
    private TestWebApplicationFactory _factory = null!;
    protected HttpClient Client { get; private set; } = null!;

    public ValueTask InitializeAsync()
    {
        _factory = new TestWebApplicationFactory();
        Client = _factory.CreateClient();
        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        Client.Dispose();
        _factory.Dispose();
        return ValueTask.CompletedTask;
    }
}