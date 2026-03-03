using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DDnsUpdater
{
    public class HostingNlDnsClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _domain;
        private const string BaseUrl = "https://api.hosting.nl";

        public HostingNlDnsClient(string apiToken, string domain)
        {
            _domain = domain.ToLowerInvariant();

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
            _httpClient.DefaultRequestHeaders.Add("API-TOKEN", apiToken);
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public async Task<List<DnsRecord>> GetDnsZoneAsync()
        {
            var response = await _httpClient.GetAsync($"/domains/{_domain}/dns");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            // Parse the wrapper object first
            using var doc = JsonDocument.Parse(json);

            // Extract the "data" array
            var dataElement = doc.RootElement.GetProperty("data");
            
            // Deserialize just the data array
            var records = JsonSerializer.Deserialize<List<DnsRecord>>(
                dataElement.GetRawText(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return records ?? new List<DnsRecord>();
        }

        public async Task<bool> UpdateDnsRecordAsync(DnsRecord record)
        {
            if (!record.Id.HasValue)
            {
                throw new ArgumentException("Record ID is required for updates");
            }

            var json = JsonSerializer.Serialize(new[] { record });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/domains/{_domain}/dns", content);
            return response.IsSuccessStatusCode;
        }

        public DnsRecord? FindRootRecord(List<DnsRecord> records, string recordType)
        {
            foreach (var record in records)
            {
                if (!IsMatchingRecord(record, recordType))
                {
                    continue;
                }

                return record;
            }

            return null;
        }

        private bool IsMatchingRecord(DnsRecord record, string recordType)
        {
            if (!record.Type.Equals(recordType, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (record.Name.Equals(_domain, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (record.Name.Equals("@", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (record.Name.Equals($"{_domain}.", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}