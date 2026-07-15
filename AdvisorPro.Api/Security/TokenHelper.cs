using System.Security.Cryptography;

namespace AdvisorPro.Api.Security
{
    public static class TokenHelper
    {
        public static string GenerateRefreshToken()
        {
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            return refreshToken;
        }
    }
}
