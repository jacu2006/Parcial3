using System.Text;

namespace AutenticacionBCrypt.Services
{
    // Utilidades para capturar texto obligatorio y contraseñas enmascaradas desde consola.
    public static class ConsolaEntrada
    {
        public static string LeerTextoObligatorio(string etiqueta)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string? valor = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(valor))
                {
                    return valor;
                }

                Console.WriteLine("Este campo no puede quedar vacío. Intente nuevamente.");
            }
        }

        public static string LeerPasswordEnmascarado(string etiqueta)
        {
            Console.Write(etiqueta);
            var buffer = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(intercept: true);
                if (tecla.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return buffer.ToString();
                }

                if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (buffer.Length > 0)
                    {
                        buffer.Length--;
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(tecla.KeyChar))
                {
                    buffer.Append(tecla.KeyChar);
                    Console.Write('*');
                }
            }
        }
    }
}
