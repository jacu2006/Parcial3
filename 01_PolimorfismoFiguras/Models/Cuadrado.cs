namespace PolimorfismoFiguras.Models
{
    // Representa un cuadrado definido por la longitud de su lado.
    public sealed class Cuadrado : Figura
    {
        public double Lado { get; }

        public Cuadrado(double lado)
        {
            Lado = ValidarMedidaPositiva(lado, nameof(lado));
        }

        public override double CalcularArea() => Lado * Lado;

        public override double CalcularPerimetro() => 4 * Lado;
    }
}
