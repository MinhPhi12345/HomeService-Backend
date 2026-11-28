using System.Security.Cryptography;
using System.Text;

namespace HomeService.Api.Services;

/// <summary>Băm access token để lưu vào Users.CurrentTokenHash (không lưu token gốc).</summary>
public static class SessionTokens
{
    public static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}