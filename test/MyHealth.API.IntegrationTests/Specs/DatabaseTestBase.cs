using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyHealth.API.Infrastructure;
using MyHealth.API.Infrastructure.Fixtures;
using Xunit;

namespace MyHealth.API.Specs
{
    [Collection(Collections.Database)]
    public abstract class DatabaseTestBase : IDisposable
    {
        protected DatabaseTestBase()
        {
            // Arrange
            Factory = new TestAppFactory();
        }

        protected TestAppFactory Factory { get; }

        // The seeded logins come from the app's own appsettings.json.
        protected IConfiguration Settings => Factory.Services.GetRequiredService<IConfiguration>();

        protected HttpClient Anonymous() => Factory.CreateBrowser();

        protected Task<HttpClient> LoginAsAdmin() =>
            Anonymous().LoginAsync(Settings["DefaultAdminUsername"], Settings["DefaultAdminPassword"]);

        protected Task<HttpClient> LoginAsUser() =>
            Anonymous().LoginAsync(Settings["DefaultUsername"], Settings["DefaultPassword"]);

        protected Task<HttpClient> LoginAsTenantManager() =>
            Anonymous().LoginAsync(TestAppFactory.TenantManagerUserName, TestAppFactory.TenantManagerPassword);

        public void Dispose()
        {
            Factory.Dispose();
        }
    }
}
