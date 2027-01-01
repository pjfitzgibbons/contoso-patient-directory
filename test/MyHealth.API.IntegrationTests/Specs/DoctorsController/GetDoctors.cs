using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using MyHealth.API.Infrastructure;
using MyHealth.Model;
using Xunit;

namespace MyHealth.API.Specs.DoctorsController
{
    public class GetDoctors : DatabaseTestBase
    {
        private static readonly string FirstPage = Api.Get.Doctors.WithQuery(new Dictionary<string, object>
        {
            ["pageSize"] = 5,
            ["pageCount"] = 0
        });

        [Fact]
        public async Task Administrator_Can_GetDoctors()
        {
            var client = (await LoginAsAdmin()).ForTenant(1);

            await AssertDoctorsReturned(client);
        }

        [Fact]
        public async Task Tenants_Can_GetDoctors()
        {
            var client = (await LoginAsTenantManager()).ForTenant(1);

            await AssertDoctorsReturned(client);
        }

        [Fact]
        public async Task Users_Can_GetDoctors()
        {
            var client = (await LoginAsUser()).ForTenant(1);

            await AssertDoctorsReturned(client);
        }

        private static async Task AssertDoctorsReturned(HttpClient client)
        {
            var response = await client.GetAsync(FirstPage);

            response.EnsureSuccessStatusCode();
            var doctors = await response.Content.ReadAsAsync<Doctor[]>();
            doctors.Should().NotBeEmpty();
        }
    }
}
