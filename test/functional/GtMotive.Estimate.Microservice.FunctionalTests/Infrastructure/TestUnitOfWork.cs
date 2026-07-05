using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure
{
    internal sealed class TestUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task<int> Save()
        {
            SaveCount++;
            return Task.FromResult(1);
        }
    }
}
