namespace AutenticacionBCrypt.Models
{
    // Credenciales almacenadas para validar un inicio de sesión.
    public sealed record CredencialesUsuario(string PasswordHash, string NombreCompleto);
}
