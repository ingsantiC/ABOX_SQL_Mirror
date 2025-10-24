namespace Adapting.Common.Util
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    /// Funciones para el cálculo de salts y hashing de contraseñas.
    /// Implementación basada en http://davidhayden.com/blog/dave/archive/2004/02/16/157.aspx
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// Crea un salt para la generación segura de hashes. Debe almacenarse junto con el hash
        /// completo de la contraseña para poder validar correctamente.
        /// </summary>
        /// <returns>Un string con el salt en base64 de 12 caracteres.</returns>
        public static string CreateSalt()
        {
            return CreateSalt(8);
        }

        /// <summary>
        /// Crea un salt para la generación segura de hashes. Debe almacenarse junto con el hash
        /// completo de la contraseña para poder validar correctamente.
        /// </summary>
        /// <param name="size">El tamaño del salt en bytes. Habitualmente 8. Es importante resaltar
        /// que la longitud en caracteres del salt es mayor que la de bytes.</param>
        /// <returns>Un string con el salt en base64</returns>
        public static string CreateSalt(int size)
        {
            // Genera un número criptográfico aleatorio
            var rng = new RNGCryptoServiceProvider();

            byte[] buff = new byte[size];

            rng.GetBytes(buff);

            // Devuelve un string en Base64
            return Convert.ToBase64String(buff);
        }

        /// <summary>
        /// Crea un hash SHA1 de la contraseña y el salt especificado.
        /// </summary>
        /// <param name="password">La contraseña en claro.</param>
        /// <param name="salt">El salt calculado con <see cref="CreateSalt()" /> o obtenido de la fuente de datos.</param>
        /// <returns>Un string con el hash en Base64 de la contraseña y el salt.</returns>
        public static string CreatePasswordHash(string password, string salt)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            if (string.IsNullOrEmpty(salt))
            {
                throw new ArgumentNullException(nameof(salt));
            }

            var saltAndPassword = string.Concat(password, salt);

            var algorithm = SHA1.Create();

            var hashedPassword = algorithm.ComputeHash(Encoding.UTF8.GetBytes(saltAndPassword));

            return Convert.ToBase64String(hashedPassword);
        }

        /// <summary>
        /// Genera una contraseña aleatorio
        /// </summary>
        /// <returns></returns>
        public static string GenerateNewPassword()
        {
            return PasswordGenerator.Generate();
        }

        /// <summary>
        /// Genera una contraseña aleatoria de una longitud determinada
        /// </summary>
        public static string GenerateNewPassword(int length)
        {
            return PasswordGenerator.Generate(length);
        }

        /// <summary>
        /// Genera una contraseña
        /// </summary>
        /// <param name="minLength">Longitud mínima que tendrá la contraseña</param>
        /// <param name="maxLength">Longitud máxima</param>
        /// <returns>La nueva contraseña</returns>
        public static string GenerateNewPassword(int minLength, int maxLength)
        {
            return PasswordGenerator.Generate(minLength, maxLength);
        }

    }
}
