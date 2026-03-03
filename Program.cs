using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DDnsUpdater
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var domain = GetDomain();

            Console.WriteLine($"Updating DNS for {domain}...");

            var apiToken = GetApiToken();
            var ipv4 = await IpifyClient.GetPublicIPv4Async();
            var ipv6 = await IpifyClient.GetPublicIPv6Async();

            LogIpAddresses(ipv4, ipv6);

            using var dnsClient = new HostingNlDnsClient(apiToken, domain);
            var records = await dnsClient.GetDnsZoneAsync();

            Console.WriteLine($"Found {records.Count} DNS records");

            await UpdateIpv4RecordAsync(dnsClient, records, ipv4);
            await UpdateIpv6RecordAsync(dnsClient, records, ipv6);

            Console.WriteLine("DNS update completed!");
        }

        private static string GetDomain()
        {
            var domain = Environment.GetEnvironmentVariable("HOSTINGNL_DOMAIN");

            if (string.IsNullOrEmpty(domain))
            {
                throw new InvalidOperationException("HOSTINGNL_DOMAIN environment variable not set");
            }

            Console.WriteLine($"Domain: {domain}");

            return domain;
        }

        private static string GetApiToken()
        {
            var token = Environment.GetEnvironmentVariable("HOSTINGNL_API_TOKEN");

            if (string.IsNullOrEmpty(token))
            {
                throw new InvalidOperationException("HOSTINGNL_API_TOKEN environment variable not set");
            }

            return token;
        }

        private static void LogIpAddresses(string? ipv4, string? ipv6)
        {
            Console.WriteLine($"Public IPv4: {ipv4 ?? "Not available"}");
            Console.WriteLine($"Public IPv6: {ipv6 ?? "Not available"}");
        }

        private static async Task UpdateIpv4RecordAsync(HostingNlDnsClient client, List<DnsRecord> records, string? ipAddress)
        {
            if (string.IsNullOrEmpty(ipAddress))
            {
                return;
            }

            await UpdateRecordAsync(client, records, ipAddress, "A");
        }

        private static async Task UpdateIpv6RecordAsync(HostingNlDnsClient client, List<DnsRecord> records, string? ipAddress)
        {
            if (string.IsNullOrEmpty(ipAddress))
            {
                return;
            }

            await UpdateRecordAsync(client, records, ipAddress, "AAAA");
        }

        private static async Task UpdateRecordAsync(HostingNlDnsClient client, List<DnsRecord> records, string ipAddress, string recordType)
        {
            var existing = client.FindRootRecord(records, recordType);

            if (existing == null)
            {
                Console.WriteLine($"{recordType} record not found - skipping");
                return;
            }

            if (existing.Content == ipAddress)
            {
                Console.WriteLine($"{recordType} record already up-to-date: {ipAddress}");
                return;
            }

            await ApplyRecordUpdateAsync(client, existing, ipAddress, recordType);
        }

        private static async Task ApplyRecordUpdateAsync(HostingNlDnsClient client, DnsRecord record, string ipAddress, string recordType)
        {
            Console.WriteLine($"Updating {recordType} record: {record.Content} → {ipAddress}");

            record.Content = ipAddress;
            record.Ttl = 60;    // 1 minute

            var success = await client.UpdateDnsRecordAsync(record);

            Console.WriteLine(success ? "Success" : "Failed");
        }
    }
}