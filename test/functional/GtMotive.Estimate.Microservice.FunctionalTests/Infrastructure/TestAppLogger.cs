using System;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure
{
    internal sealed class TestAppLogger<T> : IAppLogger<T>
    {
        public void LogDebug(string message, params object[] args)
        {
        }

        public void LogError(
            Exception exception,
            string message,
            params object[] args)
        {
        }

        public void LogInformation(string message, params object[] args)
        {
        }

        public void LogWarning(string message, params object[] args)
        {
        }
    }
}
