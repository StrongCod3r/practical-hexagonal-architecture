using System;

namespace GtMotive.Estimate.Microservice.UnitTests.TestDoubles
{
    internal sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return utcNow;
        }
    }
}
