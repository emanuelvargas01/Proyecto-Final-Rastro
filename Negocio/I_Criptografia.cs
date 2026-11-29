
namespace Negocio
{
    public interface I_Criptografia
    {
        // Hash de contraseñas
        string GenerarHash(string contrasena);

        bool VerificarHash(
            string contrasena,
            string hashGuardado);

        // Firma digital de registros
        string FirmarRegistro(string datos);

        bool VerificarFirma(
            string datos,
            string firmaDigital);
    }
}
