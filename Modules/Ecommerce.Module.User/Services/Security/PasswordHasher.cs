using System.Security.Cryptography;
using System.Text;


namespace Ecommerce.Module.User.Services.Security
{
    public class PasswordHasher
    {
        public string HashPassword(string password)
        {
            // Generar SALT
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            string saltBase64 = Convert.ToBase64String(salt);

            // Convertir a bytes el password + salt
            byte[] combinedBytes = Encoding.UTF8.GetBytes(password + saltBase64);

            // Generar hash SHA256
            using var sha = SHA256.Create();
            byte[] hashBytes = sha.ComputeHash(combinedBytes);
            string hashBase64 = Convert.ToBase64String(hashBytes);

            // Guardar formato: "salt:hash"
            return $"{saltBase64}:{hashBase64}";
        }

        public bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split(':');
            string saltBase64 = parts[0];
            string hashBase64 = parts[1];

            byte[] combinedBytes = Encoding.UTF8.GetBytes(password + saltBase64);

            using var sha = SHA256.Create();
            byte[] hashBytes = sha.ComputeHash(combinedBytes);
            string computedHash = Convert.ToBase64String(hashBytes);

            return computedHash == hashBase64;
        }
    }
}
