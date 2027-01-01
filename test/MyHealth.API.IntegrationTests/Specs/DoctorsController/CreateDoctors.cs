using System.Net.Http;
using System.Threading.Tasks;
using MyHealth.API.Infrastructure;
using MyHealth.Model;
using Xunit;

namespace MyHealth.API.Specs.DoctorsController
{
    public class CreateDoctors : DatabaseTestBase
    {
        private readonly Doctor _validDoctor = new Doctor
        {
            TenantId = 1,
            Address = ""
        };

        [Fact]
        public async Task Administrator_Can_Create_Doctors()
        {
            var client = await LoginAsAdmin();

            (await client.PostJsonAsync(Api.Post.Doctors, _validDoctor)).EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task Tenant_Can_Create_Doctors()
        {
            var client = await LoginAsTenantManager();

            (await client.PostJsonAsync(Api.Post.Doctors, _validDoctor)).EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task Users_Can_Create_Doctors()
        {
            var client = await LoginAsUser();

            (await client.PostJsonAsync(Api.Post.Doctors, _validDoctor)).EnsureSuccessStatusCode();
        }
    }
}
