using System.Globalization;
using System.Text;
using PolimorfismoFiguras.Models;

Console.OutputEncoding = Encoding.UTF8;

Figura[] figuras =
[
    new Rectangulo(8, 5),
    new Cuadrado(4),
    new Triangulo(3, 4, 5),
    new Rectangulo(2.5, 10),
    new Triangulo(6, 6, 6)
];

ImprimirTablaFiguras(figuras);

static void ImprimirTablaFiguras(Figura[] coleccion)
{
    const string separador = "--------------------------------------";

    Console.WriteLine("=== Reporte de Figuras Geométricas (Polimorfismo) ===\n");
    Console.WriteLine($"{"Figura",-12}{"Área",12}{"Perímetro",14}");
    Console.WriteLine(separador);

    foreach (Figura figura in coleccion)
    {
        string area = figura.CalcularArea().ToString("F2", CultureInfo.InvariantCulture);
        string perimetro = figura.CalcularPerimetro().ToString("F2", CultureInfo.InvariantCulture);
        Console.WriteLine($"{figura.Nombre,-12}{area,12}{perimetro,14}");
    }

    Console.WriteLine(separador);
    Console.WriteLine($"Total de figuras evaluadas: {coleccion.Length}");
}
