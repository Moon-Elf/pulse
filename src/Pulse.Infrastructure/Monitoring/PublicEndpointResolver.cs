using System.Net;
using System.Net.Sockets;

namespace Pulse.Infrastructure.Monitoring;

public class PublicEndpointResolver
{
    public async Task<IPAddress[]> ResolveAsync(
        Uri uri,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(uri);

        if (!uri.IsAbsoluteUri ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "Only absolute HTTP and HTTPS URLs are permitted.");
        }

        if (string.IsNullOrWhiteSpace(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new InvalidOperationException(
                "The URL contains an invalid host or user information.");
        }

        IPAddress[] addresses;

        if (IPAddress.TryParse(uri.Host, out var literalAddress))
        {
            addresses = [literalAddress];
        }
        else
        {
            addresses = await Dns.GetHostAddressesAsync(
                uri.DnsSafeHost,
                cancellationToken);
        }

        if (addresses.Length == 0)
        {
            throw new InvalidOperationException(
                "The hostname did not resolve to an IP address.");
        }

        if (addresses.Any(address => !IsPublicAddress(address)))
        {
            throw new InvalidOperationException(
                "The destination resolves to a non-public IP address.");
        }

        return addresses;
    }

    private static bool IsPublicAddress(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (IPAddress.IsLoopback(address) ||
            address.Equals(IPAddress.Any) ||
            address.Equals(IPAddress.IPv6Any) ||
            address.Equals(IPAddress.None) ||
            address.Equals(IPAddress.IPv6None))
        {
            return false;
        }

        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            return IsPublicIPv4(address);
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            return IsPublicIPv6(address);
        }

        return false;
    }

    private static bool IsPublicIPv4(IPAddress address)
    {
        var bytes = address.GetAddressBytes();

        return !(
            bytes[0] == 0 ||
            bytes[0] == 10 ||
            bytes[0] == 127 ||
            (bytes[0] == 100 && bytes[1] >= 64 && bytes[1] <= 127) ||
            (bytes[0] == 169 && bytes[1] == 254) ||
            (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
            (bytes[0] == 192 && bytes[1] == 0 && bytes[2] == 0) ||
            (bytes[0] == 192 && bytes[1] == 0 && bytes[2] == 2) ||
            (bytes[0] == 192 && bytes[1] == 168) ||
            (bytes[0] == 192 && bytes[1] == 88 && bytes[2] == 99) ||
            (bytes[0] == 198 && (bytes[1] == 18 || bytes[1] == 19)) ||
            (bytes[0] == 198 && bytes[1] == 51 && bytes[2] == 100) ||
            (bytes[0] == 203 && bytes[1] == 0 && bytes[2] == 113) ||
            bytes[0] >= 224
        );
    }

    private static bool IsPublicIPv6(IPAddress address)
    {
        var bytes = address.GetAddressBytes();

        // Permit only global unicast space: 2000::/3.
        if ((bytes[0] & 0xE0) != 0x20)
        {
            return false;
        }

        // Reject documentation prefix 2001:db8::/32.
        if (bytes[0] == 0x20 &&
            bytes[1] == 0x01 &&
            bytes[2] == 0x0D &&
            bytes[3] == 0xB8)
        {
            return false;
        }

        // Reject benchmarking prefix 2001:0002::/48.
        if (bytes[0] == 0x20 &&
            bytes[1] == 0x01 &&
            bytes[2] == 0x00 &&
            bytes[3] == 0x02)
        {
            return false;
        }

        return !address.IsIPv6Multicast &&
               !address.IsIPv6LinkLocal &&
               !address.IsIPv6SiteLocal;
    }
}
