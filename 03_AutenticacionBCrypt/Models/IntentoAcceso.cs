namespace AutenticacionBCrypt.Models
{
    // Registro de auditoría de un intento de inicio de sesión.
    public sealed record IntentoAcceso(string NombreUsuario, bool Exitoso, DateTime Fecha);
}
