using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace DDnsUpdater
{
    public static class IpifyClient
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public static async Task<string?> GetPublicIPv4Async()
        {
            return await GetAddressAsync("https://api.ipify.org");
        }

        public static async Task<string?> GetPublicIPv6Async()
        {
            return await GetAddressAsync("https://api6.ipify.org");
        }

        private static async Task<string?> GetAddressAsync(string url)
        {
            try
            {
                return await _httpClient.GetStringAsync(url);
            }
            catch
            {
                return null;
            }
        }
    }
}