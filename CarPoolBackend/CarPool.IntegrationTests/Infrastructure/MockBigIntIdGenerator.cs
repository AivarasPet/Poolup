using Carpool.Application.Interfaces.Services;

namespace CarPool.IntegrationTests.Infrastructure;

public class MockBigIntIdGenerator : IBigIntIdGenerator
{
    private long _currentId = 1000000000000000000L; // Start with a large number for testing
    
    public long CreateId()
    {
        return Interlocked.Increment(ref _currentId);
    }
}