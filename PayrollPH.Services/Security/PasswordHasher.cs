using System.Drawing.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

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

            using var pbdkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                Algorithm
                );

            var key = pbdkdf2.GetBytes( KeySize );

            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";

        }

        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash)) 
                return false;

            var parts = storedHash.Split('.',3);
            if (parts.Length != 3) return false;

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] key = Convert.FromBase64String(parts[2]);

            using var pbdkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                Algorithm
                );
            var keyToCheck = pbdkdf2.GetBytes(KeySize);
            //MessageBox.Show(PasswordHasher.Hash("Montech22"));

            //byte[] actualKey = KeyDerivation.Pbkdf2(
            //    password,
            //    salt,
            //    KeyDerivationPrf.HMACSHA256,
            //    iterations,
            //    KeySize
            //);

            return CryptographicOperations.FixedTimeEquals(key, keyToCheck);
        }
    }
}
