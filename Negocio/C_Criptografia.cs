
using System;
using System.Security.Cryptography;
using System.Text;
using System.IO;
namespace Negocio
{
    public class C_Criptografia : I_Criptografia
    {
        // =========================================
        // GENERAR HASH DE CONTRASEÑA
        // =========================================
        public string GenerarHash(string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena))
                throw new ArgumentException(
                    "La contraseña no puede estar vacía.");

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

        // =========================================
        // VERIFICAR HASH DE CONTRASEÑA
        // =========================================
        public bool VerificarHash(
            string contrasena,
            string hashGuardado)
        {
            if (string.IsNullOrEmpty(contrasena) ||
                string.IsNullOrEmpty(hashGuardado))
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

        // =========================================
        // FIRMAR REGISTRO CON RSA
        // =========================================
        public string FirmarRegistro(string datos)
        {
            if (string.IsNullOrWhiteSpace(datos))
                throw new ArgumentException(
                    "No hay datos para firmar.");

            using (RSA rsa = ObtenerClavePrivada())
            {
                byte[] contenido =
                    Encoding.UTF8.GetBytes(datos);

                byte[] firma = rsa.SignData(
                    contenido,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1);

                return Convert.ToBase64String(firma);
            }
        }

        // =========================================
        // VERIFICAR FIRMA DIGITAL
        // =========================================
        public bool VerificarFirma(
            string datos,
            string firmaDigital)
        {
            if (string.IsNullOrWhiteSpace(datos) ||
                string.IsNullOrWhiteSpace(firmaDigital))
                return false;

            try
            {
                byte[] contenido =
                    Encoding.UTF8.GetBytes(datos);

                byte[] firma =
                    Convert.FromBase64String(firmaDigital);

                using (RSA rsa = ObtenerClavePublica())
                {
                    return rsa.VerifyData(
                        contenido,
                        firma,
                        HashAlgorithmName.SHA256,
                        RSASignaturePadding.Pkcs1);
                }
            }
            catch (FormatException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        // =========================================
        // OBTENER CLAVE PRIVADA
        // =========================================

        private static readonly object bloqueoClaves = new object();

        private string ObtenerCarpetaClaves()
        {
            string carpeta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "App_Data");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            return carpeta;
        }

        private byte[] ObtenerEntropia()
        {
            return Encoding.UTF8.GetBytes("RASTRO_RSA_KEY_V1");
        }

        // =========================================
        // CREAR LAS CLAVES UNA SOLA VEZ
        // =========================================
        private void AsegurarClaves()
        {
            lock (bloqueoClaves)
            {
                string carpeta = ObtenerCarpetaClaves();

                string rutaPrivada = Path.Combine(
                    carpeta, "rastro_private.key");

                string rutaPublica = Path.Combine(
                    carpeta, "rastro_public.key");

                bool existePrivada = File.Exists(rutaPrivada);
                bool existePublica = File.Exists(rutaPublica);

                if (existePrivada && existePublica)
                    return;

                if (existePrivada || existePublica)
                {
                    throw new InvalidOperationException(
                        "Falta una de las claves RSA de RASTRO. " +
                        "No se generará un nuevo par automáticamente.");
                }

                using (RSACryptoServiceProvider rsa =
                    new RSACryptoServiceProvider(2048))
                {
                    rsa.PersistKeyInCsp = false;

                    string clavePrivada = rsa.ToXmlString(true);
                    string clavePublica = rsa.ToXmlString(false);

                    byte[] datosPrivados =
                        Encoding.UTF8.GetBytes(clavePrivada);

                    byte[] claveProtegida = ProtectedData.Protect(
                        datosPrivados,
                        ObtenerEntropia(),
                        DataProtectionScope.LocalMachine);

                    File.WriteAllBytes(rutaPrivada, claveProtegida);

                    File.WriteAllText(
                        rutaPublica,
                        clavePublica,
                        Encoding.UTF8);
                }
            }
        }

        // =========================================
        // OBTENER CLAVE PRIVADA
        // =========================================
        private RSA ObtenerClavePrivada()
        {
            AsegurarClaves();

            string ruta = Path.Combine(
                ObtenerCarpetaClaves(),
                "rastro_private.key");

            byte[] claveProtegida = File.ReadAllBytes(ruta);

            byte[] datosPrivados = ProtectedData.Unprotect(
                claveProtegida,
                ObtenerEntropia(),
                DataProtectionScope.LocalMachine);

            string claveXml =
                Encoding.UTF8.GetString(datosPrivados);

            RSACryptoServiceProvider rsa =
                new RSACryptoServiceProvider();

            rsa.PersistKeyInCsp = false;
            rsa.FromXmlString(claveXml);

            return rsa;
        }

        // =========================================
        // OBTENER CLAVE PÚBLICA
        // =========================================
        private RSA ObtenerClavePublica()
        {
            AsegurarClaves();

            string ruta = Path.Combine(
                ObtenerCarpetaClaves(),
                "rastro_public.key");

            string claveXml = File.ReadAllText(
                ruta,
                Encoding.UTF8);

            RSACryptoServiceProvider rsa =
                new RSACryptoServiceProvider();

            rsa.PersistKeyInCsp = false;
            rsa.FromXmlString(claveXml);

            return rsa;
        }

    }
}
