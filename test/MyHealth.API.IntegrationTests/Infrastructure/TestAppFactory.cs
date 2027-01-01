using System;
using System.Linq;
using System.Net.Http;
using FluentAssertions;
using System.Security.Claims;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MyHealth.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyHealth.Data.Infraestructure;
using MyHealth.Model;
using MyHealth.Web;

namespace MyHealth.API.Infrastructure
{
    // Runs the app's real Startup. The connection string comes from ConnectionStrings__DefaultConnection, as bin/test sets it.
    public class TestAppFactory : WebApplicationFactory<Program>
    {
        public const string TenantManagerUserName = "TenantManager";
        public const string TenantManagerPassword = "P2ssw0rd@tm1";

        private readonly string _isolatedDatabase;

        public TestAppFactory() { }

        // A test that damages data passes a name to run on its own database, leaving the shared one intact. Dispose deletes it.
        public TestAppFactory(string isolatedDatabase)
        {
            _isolatedDatabase = isolatedDatabase;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            if (_isolatedDatabase == null)
                return;

            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string> { ["ConnectionStrings:DefaultConnection"] = IsolatedConnectionString() }));
        }

        private string IsolatedConnectionString()
        {
            var shared = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
            return new SqlConnectionStringBuilder(shared) { InitialCatalog = _isolatedDatabase }.ConnectionString;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing && _isolatedDatabase != null)
            {
                var options = new DbContextOptionsBuilder<MyHealthContext>().UseAzureSql(IsolatedConnectionString()).Options;
                using var db = new MyHealthContext(options);
                db.Database.EnsureDeleted();
            }
        }

        // WebApplicationFactory builds the host without running Program.Main, so seed the database as Main does.
        protected override IHost CreateHost(IHostBuilder builder)
        {
            var host = base.CreateHost(builder);

            using var scope = host.Services.CreateScope();
            var initializer = scope.ServiceProvider.GetRequiredService<MyHealthDataInitializer>();
            initializer.InitializeDatabaseAsync(scope.ServiceProvider).GetAwaiter().GetResult();

            EnsureTenantManager(host.Services);

            return host;
        }

        // The seed has no login with only ManageTenants, so the tests add one. Skipped if it already exists.
        private static void EnsureTenantManager(IServiceProvider rootServices)
        {
            // The initializer disposes the context of its own scope, so use a fresh one.
            using var scope = rootServices.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            if (users.FindByNameAsync(TenantManagerUserName).GetAwaiter().GetResult() != null)
                return;

            var tenantManager = new ApplicationUser { UserName = TenantManagerUserName, TenantId = 1 };
            users.CreateAsync(tenantManager, TenantManagerPassword).GetAwaiter().GetResult().Succeeded.Should().BeTrue();
            var claimResult = users.AddClaimAsync(tenantManager, new Claim("ManageTenants", "Allowed")).GetAwaiter().GetResult();
            claimResult.Succeeded.Should().BeTrue(string.Join("; ", claimResult.Errors.Select(e => e.Description)));
        }

        // Redirects stay visible so a test can see the app refuse a request.
        public HttpClient CreateBrowser()
        {
            return CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        }
    }
}
