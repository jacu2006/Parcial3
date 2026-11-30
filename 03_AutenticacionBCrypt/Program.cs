using System.Text;
using AutenticacionBCrypt.Data;
using AutenticacionBCrypt.Models;
using AutenticacionBCrypt.Services;
using MySql.Data.MySqlClient;

const string CadenaConexion =
    "Server=localhost;Port=3306;Database=LoginBCrypt;Uid=root;Pwd=demo";
const int FactorTrabajo = 12;
const int LongitudMinimaPassword = 6;

Console.OutputEncoding = Encoding.UTF8;

var repositorio = new AutenticacionRepositorio(CadenaConexion);
bool continuar = true;

while (continuar)
{
    MostrarMenu();
    string? opcion = Console.ReadLine()?.Trim();

    try
    {
        switch (opcion)
        {
            case "1":
                RegistrarUsuario(repositorio);
                break;
            case "2":
                IniciarSesion(repositorio);
                break;
            case "3":
                MostrarHistorialIntentos(repositorio);
                break;
            case "0":
                continuar = false;
                Console.WriteLine("Saliendo del sistema. ¡Hasta luego!");
                break;
            default:
                Console.WriteLine("Opción no reconocida. Seleccione un número del 0 al 3.");
                break;
        }
    }
    catch (MySqlException ex)
    {
        Console.WriteLine($"Error al comunicarse con MySQL: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Se produjo un error inesperado: {ex.Message}");
    }
}

static void MostrarMenu()
{
    Console.WriteLine("\n===== SISTEMA DE LOGIN CON BCRYPT =====");
    Console.WriteLine("1. Registrar nuevo usuario (generar hash)");
    Console.WriteLine("2. Iniciar sesión (verificar con BCrypt.Verify)");
    Console.WriteLine("3. Ver historial de intentos");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");
}

static void RegistrarUsuario(AutenticacionRepositorio repositorio)
{
    string usuario = ConsolaEntrada.LeerTextoObligatorio("Nombre de usuario: ");
    string nombreCompleto = ConsolaEntrada.LeerTextoObligatorio("Nombre completo: ");
    string password = ConsolaEntrada.LeerPasswordEnmascarado("Contraseña (mínimo 6 caracteres): ");

    if (password.Length < LongitudMinimaPassword)
    {
        Console.WriteLine($"La contraseña debe contener al menos {LongitudMinimaPassword} caracteres.");
        return;
    }

    if (repositorio.ExisteUsuario(usuario))
    {
        Console.WriteLine($"El usuario '{usuario}' ya existe en el sistema.");
        return;
    }

    string hash = BCrypt.Net.BCrypt.HashPassword(password, FactorTrabajo);
    Console.WriteLine($"Hash generado: {hash}");

    repositorio.GuardarUsuario(usuario, nombreCompleto, hash);
    Console.WriteLine("Usuario registrado correctamente. Solo se guardó el hash seguro, no la contraseña.");
}

static void IniciarSesion(AutenticacionRepositorio repositorio)
{
    string usuario = ConsolaEntrada.LeerTextoObligatorio("Usuario: ");
    string password = ConsolaEntrada.LeerPasswordEnmascarado("Contraseña: ");

    CredencialesUsuario? credenciales = repositorio.ObtenerCredenciales(usuario);
    bool exitoso = credenciales is not null && BCrypt.Net.BCrypt.Verify(password, credenciales.PasswordHash);

    repositorio.RegistrarIntento(usuario, exitoso);

    if (exitoso)
    {
        Console.WriteLine($"\n¡Acceso concedido! Bienvenido(a), {credenciales!.NombreCompleto} ({usuario}).");
        return;
    }

    Console.WriteLine("\nAcceso denegado: usuario o contraseña incorrectos.");
}

static void MostrarHistorialIntentos(AutenticacionRepositorio repositorio)
{
    IReadOnlyList<IntentoAcceso> intentos = repositorio.ObtenerUltimosIntentos();

    if (intentos.Count == 0)
    {
        Console.WriteLine("\nNo hay intentos de acceso registrados todavía.");
        return;
    }

    string separador = new('-', 52);
    Console.WriteLine($"\n{"Usuario",-20}{"Resultado",-12}{"Fecha",-20}");
    Console.WriteLine(separador);

    foreach (IntentoAcceso intento in intentos)
    {
        string resultado = intento.Exitoso ? "Exitoso" : "Fallido";
        Console.WriteLine($"{intento.NombreUsuario,-20}{resultado,-12}{intento.Fecha:dd/MM/yyyy HH:mm:ss}");
    }
}
