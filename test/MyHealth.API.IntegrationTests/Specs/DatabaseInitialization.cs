using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyHealth.Data;
using Xunit;

namespace MyHealth.API.Specs
{
    public class DatabaseInitialization : DatabaseTestBase
    {
        [Fact]
        public async Task Starting_Again_Does_Not_Seed_Again()
        {
            // The base class has already started the app once.
            using var restarted = new HostBuilder()
                .ConfigureWebHost(web => web.UseTestServer().UseStartup<TestStartup>())
                .Start();
            using var scope = restarted.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<MyHealthContext>();

            (await db.Database.GetAppliedMigrationsAsync()).Should().NotBeEmpty();
            (await db.Tenants.CountAsync()).Should().Be(1);
        }

        [Fact]
        public async Task Starting_After_All_Users_Are_Deleted_Does_Not_Seed_Again()
        {
            using (var scope = Server.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<MyHealthContext>();
                db.Users.RemoveRange(db.Users);
                await db.SaveChangesAsync();
            }

            using var restarted = new HostBuilder()
                .ConfigureWebHost(web => web.UseTestServer().UseStartup<TestStartup>())
                .Start();
            using var restartedScope = restarted.Services.CreateScope();
            var restartedDb = restartedScope.ServiceProvider.GetRequiredService<MyHealthContext>();

            (await restartedDb.Users.CountAsync()).Should().Be(0);
            (await restartedDb.Tenants.CountAsync()).Should().Be(1);
        }
    }
}
