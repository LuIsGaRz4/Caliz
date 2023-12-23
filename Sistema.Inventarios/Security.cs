
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;


namespace Sistema.Inventarios
{
    /// <summary>
    /// Clase para encriptar información sensible
    /// </summary>
    internal class Security
    {
        #region Constructor
        public Security()
        {

        }
        #endregion

        #region Methods
        internal string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var random_number = RandomNumberGenerator.Create())
            {
                random_number.GetBytes(salt);
            }

            string hashing = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 1000,
                numBytesRequested: 32));

            return $"{Convert.ToBase64String(salt)}:{hashing}";
        }

        internal bool PasswordValidation(string password, string BDpassword)
        {
            var split = BDpassword.Split(':');
            var salt = Convert.FromBase64String(split[0]);
            var hash = split[1];

            string hashing = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 1000,
                numBytesRequested: 32));

            return hash == hashing;
        }
    }
    #endregion
}