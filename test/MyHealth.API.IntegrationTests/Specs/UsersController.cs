using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace MyHealth.API.Specs
{
    public class UsersController : DatabaseTestBase
    {
        [Fact]
        public async Task Administrator_Can_List_Users()
        {
            var client = await LoginAsAdmin();

            var response = await client.GetAsync(Api.Get.Users);

            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task User_Is_Refused_The_Users_List()
        {
            var client = await LoginAsUser();

            var response = await client.GetAsync(Api.Get.Users);

            // The Identity cookie handler answers a forbidden request with a redirect to AccessDenied.
            response.StatusCode.Should().Be(HttpStatusCode.Redirect);
            response.Headers.Location.ToString().Should().Contain("/Account/AccessDenied");
        }
    }
}
