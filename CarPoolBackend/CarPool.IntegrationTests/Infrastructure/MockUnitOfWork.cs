using Carpool.Application.Interfaces;
using Infrastructure.BaseDbContexts;

namespace CarPool.IntegrationTests.Infrastructure
{
    public class MockUnitOfWork : IUnitOfWork
    {
        private readonly CarPoolDbContext _context;

        public MockUnitOfWork(CarPoolDbContext context)
        {
            _context = context;
        }

        public Task BeginTransactionAsync()
        {
            // InMemory database doesn't support transactions, so we just return completed task
            return Task.CompletedTask;
        }

        public Task CommitTransactionAsync()
        {
            // InMemory database doesn't support transactions, so we just return completed task
            return Task.CompletedTask;
        }

        public Task RollbackTransactionAsync()
        {
            // InMemory database doesn't support transactions, so we just return completed task
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}