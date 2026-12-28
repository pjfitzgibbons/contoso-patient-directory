using System;
using Microsoft.AspNetCore.TestHost;
using MyHealth.API.Infrastructure.Fixtures;
using Xunit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace MyHealth.API.Specs
{
    [Collection(Collections.Database)]
    public abstract class DatabaseTestBase : IDisposable
    {
        private readonly IHost _host;

        protected DatabaseTestBase()
        {
            // Arrange
            _host = new HostBuilder()
                .ConfigureWebHost(web => web.UseTestServer().UseStartup<TestStartup>())
                .Start();

            Server = _host.GetTestServer();
        }

        protected TestServer Server { get; }

        public void Dispose()
        {
            _host.Dispose();
        }
    }
}
