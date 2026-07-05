using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb
{
    /// <summary>
    /// Defines the commit boundary for MongoDB use cases.
    /// </summary>
    /// <remarks>
    /// MongoDB repository operations are persisted atomically when executed, so committing does not
    /// flush an additional change tracker. The unit of work keeps the application contract explicit
    /// and allows a transactional implementation to be introduced without changing use cases.
    /// </remarks>
    public sealed class MongoUnitOfWork : IUnitOfWork
    {
        /// <inheritdoc />
        public Task<int> Save()
        {
            return Task.FromResult(0);
        }
    }
}
