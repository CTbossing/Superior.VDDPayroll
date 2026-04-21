using System.Security.Cryptography;

namespace PayrollPH.Services.Security
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;        // 128-bit
        private const int KeySize = 32;         // 256-bit
        private const int Iterations = 100_000;

        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        public static string Hash(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty");

            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[SaltSize];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                Algorithm
            );

            var key = pbkdf2.GetBytes(KeySize);

            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }

        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            var parts = storedHash.Split('.', 3);
            if (parts.Length != 3) return false;

            // ✅ Fix — use the parsed iterations from the stored hash,
            //          not the hardcoded constant, so old hashes still verify
            //          correctly even if Iterations is changed in the future.
            if (!int.TryParse(parts[0], out int iterations))
                return false;

            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expectedKey = Convert.FromBase64String(parts[2]);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                iterations,       // ✅ using parsed value, not the constant
                Algorithm
            );

            var actualKey = pbkdf2.GetBytes(KeySize);

            return CryptographicOperations.FixedTimeEquals(expectedKey, actualKey);
        }
    }
}