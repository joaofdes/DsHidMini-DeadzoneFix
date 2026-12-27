#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace Nefarius.DsHidMini.Setup.Util;

/// <summary>
///     Trusts the self-signed certificate this fork's driver is signed with, and removes it again.
///     Every build uses a new certificate whose private key is deleted right after signing.
/// </summary>
internal static class DriverCertificate
{
    public const string FileName = "deadzone-fix.cer";
    private const string SubjectPrefix = "CN=DsHidMini Deadzone Fix ";

    // Root makes the chain valid; TrustedPublisher lets the driver install without a prompt
    private static readonly StoreName[] Stores = [StoreName.Root, StoreName.TrustedPublisher];

    public static void Trust(string path, Action<string> log)
    {
        using X509Certificate2 certificate = new(path);
        if (!IsOurs(certificate))
        {
            throw new InvalidDataException($"Unexpected driver certificate: {certificate.Subject}");
        }

        foreach (StoreName name in Stores)
        {
            using X509Store store = new(name, StoreLocation.LocalMachine);
            store.Open(OpenFlags.ReadWrite);
            store.Add(certificate);
            log($"Trusted {certificate.Thumbprint} in {name}.");
        }
    }

    public static void RemoveAll(Action<string> log)
    {
        foreach (StoreName name in Stores)
        {
            try
            {
                using X509Store store = new(name, StoreLocation.LocalMachine);
                store.Open(OpenFlags.ReadWrite);
                foreach (X509Certificate2 certificate in store.Certificates.Cast<X509Certificate2>().Where(IsOurs).ToList())
                {
                    store.Remove(certificate);
                    log($"Removed {certificate.Thumbprint} from {name}.");
                }
            }
            catch (Exception ex)
            {
                log($"Removing the driver certificate from {name} failed: {ex}");
            }
        }
    }

    private static bool IsOurs(X509Certificate2 certificate)
    {
        return certificate.Subject.StartsWith(SubjectPrefix, StringComparison.Ordinal) &&
               certificate.Subject == certificate.Issuer;
    }
}
