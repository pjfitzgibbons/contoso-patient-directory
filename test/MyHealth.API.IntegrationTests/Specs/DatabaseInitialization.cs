using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyHealth.API.Infrastructure;
using MyHealth.Data;
using Xunit;

namespace MyHealth.API.Specs
{
    public class DatabaseInitialization : DatabaseTestBase
    {
        [Fact]
        public async Task Starting_Again_Does_Not_Seed_Again()
        {
            // The factory is lazy: touching Services starts the first host, so `restarted` is a second start.
            _ = Factory.Services;
            using var restarted = new TestAppFactory();
            using var scope = restarted.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<MyHealthContext>();

            (await db.Database.GetAppliedMigrationsAsync()).Should().NotBeEmpty();
            (await db.Tenants.CountAsync()).Should().Be(1);
        }

        // Deletes every user, so it runs on its own database and leaves the shared seed for the other tests.
        [Fact]
        public async Task Starting_After_All_Users_Are_Deleted_Does_Not_Seed_Again()
        {
            using var first = new TestAppFactory("MyHealthTestsDeletedUsers");
            using (var scope = first.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<MyHealthContext>();
                db.Users.RemoveRange(db.Users);
                await db.SaveChangesAsync();
            }

            using var restarted = new TestAppFactory("MyHealthTestsDeletedUsers");
            using var restartedScope = restarted.Services.CreateScope();
            var restartedDb = restartedScope.ServiceProvider.GetRequiredService<MyHealthContext>();

            // The factory re-adds its own tenant manager on every start; only the seeded users must stay gone.
            (await restartedDb.Users.CountAsync(u => u.UserName != TestAppFactory.TenantManagerUserName)).Should().Be(0);
            (await restartedDb.Tenants.CountAsync()).Should().Be(1);
        }
    }
}
