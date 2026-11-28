using Microsoft.AspNetCore.Identity;

namespace Syllabus.Api.Helpers
{
    public static class HashHelper
    {
        private static readonly PasswordHasher<object> _hasher = new();

        public static string HashPassword(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            return _hasher.VerifyHashedPassword(null!, hash, password)
                != PasswordVerificationResult.Failed;
        }
    }
}
