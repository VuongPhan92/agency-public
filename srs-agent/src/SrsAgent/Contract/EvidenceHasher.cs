using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace DomainContracts;

public static class EvidenceHasher
{
    public static string Hash(string text, string reason)
    {
        var normalized = Normalize(text) + "|" + reason;
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));

        return Convert.ToHexString(bytes); 
    }

    private static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // normalize whitespace only, giữ nguyên nội dung
        input = input.Trim();
        input = Regex.Replace(input, @"\s+", " ");

        return input;
    }
}
