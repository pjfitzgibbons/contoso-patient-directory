using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MyHealth.API.Infrastructure
{
    public static class HttpClientExtensions
    {
        public static HttpClient ForTenant(this HttpClient client, int tenantId)
        {
            client.DefaultRequestHeaders.Add("TenantId", tenantId.ToString());

            return client;
        }

        public static Task<HttpResponseMessage> PostJsonAsync(this HttpClient client, string url, object data)
        {
            var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");

            return client.PostAsync(url, content);
        }

        // Posts the real login form. The client keeps the antiforgery and Identity cookies.
        public static async Task<HttpClient> LoginAsync(this HttpClient client, string userName, string password)
        {
            var loginPage = await client.GetStringAsync("/Account/Login");

            var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["UserName"] = userName,
                ["Password"] = password,
                ["__RequestVerificationToken"] = AntiforgeryTokenIn(loginPage)
            }));

            // A failed login re-renders the form with 200; a successful one redirects.
            if (response.StatusCode != HttpStatusCode.Redirect)
                throw new InvalidOperationException($"Login as {userName} returned {(int)response.StatusCode}.");

            return client;
        }

        private static string AntiforgeryTokenIn(string html)
        {
            return Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
        }
    }
}
