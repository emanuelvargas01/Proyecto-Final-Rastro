
using System;
using System.Security.Cryptography;

namespace Negocio
{
    public class C_Hash
    {
        public static string GenerarHash(string contrasena)
        {
            byte[] salt = new byte[16];

            using (RandomNumberGenerator generador =
                RandomNumberGenerator.Create())
            {
                generador.GetBytes(salt);
            }

            byte[] hash;

            using (Rfc2898DeriveBytes derivador =
                new Rfc2898DeriveBytes(
                    contrasena,
                    salt,
                    150000,
                    HashAlgorithmName.SHA256))
            {
                hash = derivador.GetBytes(32);
            }

            return Convert.ToBase64String(salt) + ":" +
                   Convert.ToBase64String(hash);
        }

        public static bool VerificarHash(
            string contrasena,
            string hashGuardado)
        {
            if (string.IsNullOrEmpty(hashGuardado))
                return false;

            try
            {
                string[] partes = hashGuardado.Split(':');

                if (partes.Length != 2)
                    return false;

                byte[] salt =
                    Convert.FromBase64String(partes[0]);

                byte[] hashOriginal =
                    Convert.FromBase64String(partes[1]);

                if (salt.Length != 16 || hashOriginal.Length != 32)
                    return false;

                byte[] hashCalculado;

                using (Rfc2898DeriveBytes derivador =
                    new Rfc2898DeriveBytes(
                        contrasena,
                        salt,
                        150000,
                        HashAlgorithmName.SHA256))
                {
                    hashCalculado = derivador.GetBytes(32);
                }

                int diferencia = 0;

                for (int i = 0; i < hashOriginal.Length; i++)
                {
                    diferencia |=
                        hashOriginal[i] ^ hashCalculado[i];
                }

                return diferencia == 0;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
