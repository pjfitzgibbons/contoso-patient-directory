using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyHealth.Data.Infraestructure;

namespace MyHealth.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(web => web.UseStartup<Startup>())
                .Build();

            await InitializeDatabaseAsync(host);

            await host.RunAsync();
        }

        private static async Task InitializeDatabaseAsync(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var dataInitializer = scope.ServiceProvider.GetRequiredService<MyHealthDataInitializer>();
            await dataInitializer.InitializeDatabaseAsync(scope.ServiceProvider);
        }
    }
}
