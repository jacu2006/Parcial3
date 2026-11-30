using AutenticacionBCrypt.Models;
using MySql.Data.MySqlClient;

namespace AutenticacionBCrypt.Data
{
    // Repositorio encargado de persistir usuarios y auditar intentos de acceso en MySQL.
    public sealed class AutenticacionRepositorio
    {
        private readonly string _cadenaConexion;

        public AutenticacionRepositorio(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion;
        }

        private MySqlConnection AbrirConexion()
        {
            var conexion = new MySqlConnection(_cadenaConexion);
            conexion.Open();
            return conexion;
        }

        public bool ExisteUsuario(string nombreUsuario)
        {
            using MySqlConnection conexion = AbrirConexion();
            using var comando = new MySqlCommand(
                "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @usuario",
                conexion);
            comando.Parameters.AddWithValue("@usuario", nombreUsuario);

            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }

        public void GuardarUsuario(string nombreUsuario, string nombreCompleto, string passwordHash)
        {
            using MySqlConnection conexion = AbrirConexion();
            using var comando = new MySqlCommand(
                "INSERT INTO Usuarios (NombreUsuario, NombreCompleto, PasswordHash) " +
                "VALUES (@usuario, @nombre, @hash)",
                conexion);
            comando.Parameters.AddWithValue("@usuario", nombreUsuario);
            comando.Parameters.AddWithValue("@nombre", nombreCompleto);
            comando.Parameters.AddWithValue("@hash", passwordHash);
            comando.ExecuteNonQuery();
        }

        public CredencialesUsuario? ObtenerCredenciales(string nombreUsuario)
        {
            using MySqlConnection conexion = AbrirConexion();
            using var comando = new MySqlCommand(
                "SELECT PasswordHash, NombreCompleto FROM Usuarios WHERE NombreUsuario = @usuario",
                conexion);
            comando.Parameters.AddWithValue("@usuario", nombreUsuario);

            using MySqlDataReader lector = comando.ExecuteReader();
            if (!lector.Read())
            {
                return null;
            }

            return new CredencialesUsuario(
                PasswordHash: lector.GetString(0),
                NombreCompleto: lector.GetString(1));
        }

        public void RegistrarIntento(string nombreUsuario, bool exitoso)
        {
            using MySqlConnection conexion = AbrirConexion();
            using var comando = new MySqlCommand(
                "INSERT INTO IntentosLogin (NombreUsuario, Exitoso, Fecha) " +
                "VALUES (@usuario, @exitoso, NOW())",
                conexion);
            comando.Parameters.AddWithValue("@usuario", nombreUsuario);
            comando.Parameters.AddWithValue("@exitoso", exitoso);
            comando.ExecuteNonQuery();
        }

        public IReadOnlyList<IntentoAcceso> ObtenerUltimosIntentos(int limite = 20)
        {
            var intentos = new List<IntentoAcceso>();

            using MySqlConnection conexion = AbrirConexion();
            using var comando = new MySqlCommand(
                "SELECT NombreUsuario, Exitoso, Fecha " +
                "FROM IntentosLogin ORDER BY Fecha DESC LIMIT @limite",
                conexion);
            comando.Parameters.AddWithValue("@limite", limite);

            using MySqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                intentos.Add(new IntentoAcceso(
                    NombreUsuario: lector.GetString(0),
                    Exitoso: lector.GetBoolean(1),
                    Fecha: lector.GetDateTime(2)));
            }

            return intentos;
        }
    }
}
