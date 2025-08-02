using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.BaseDbContexts;

namespace CarPool.IntegrationTests.Infrastructure;

public abstract class BaseIntegrationTest : IClassFixture<CarPoolWebApplicationFactory<CarPool.Program>>, IDisposable
{
    protected readonly HttpClient _client;
    protected readonly CarPoolWebApplicationFactory<CarPool.Program> _factory;
    protected readonly IServiceScope _scope;
    protected readonly CarPoolDbContext _context;

    protected BaseIntegrationTest(CarPoolWebApplicationFactory<CarPool.Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        _context = _scope.ServiceProvider.GetRequiredService<CarPoolDbContext>();
    }

    protected async Task<string> GetAuthTokenAsync(string phoneNumber = "+1234567890")
    {
        return await TestAuthHelper.GetAuthTokenAsync(_client, phoneNumber);
    }

    protected async Task<int> GetCurrentUserIdAsync(string token)
    {
        return await TestAuthHelper.GetCurrentUserIdAsync(_client, token);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _scope?.Dispose();
            _client?.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}