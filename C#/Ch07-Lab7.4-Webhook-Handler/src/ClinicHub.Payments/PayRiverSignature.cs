using System.Security.Cryptography;
using System.Text;

namespace ClinicHub.Payments;

/// <summary>
/// How PayRiver (an invented provider) signs webhooks: an HMAC-SHA256 of the raw body with a secret shared with
/// ClinicHub, sent as "PayRiver-Signature: sha256=&lt;hex&gt;". Real providers work much the same way.
/// </summary>
public static class PayRiverSignature
{
    public static string Sign(string body, string secret)
    {
        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body));
        return "sha256=" + Convert.ToHexStringLower(hash);
    }
}
