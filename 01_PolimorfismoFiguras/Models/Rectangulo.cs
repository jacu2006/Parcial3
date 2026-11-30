namespace PolimorfismoFiguras.Models
{
    // Representa un rectángulo definido por su base y altura.
    public sealed class Rectangulo : Figura
    {
        public double Base { get; }
        public double Altura { get; }

        public Rectangulo(double baseMedida, double altura)
        {
            Base = ValidarMedidaPositiva(baseMedida, nameof(baseMedida));
            Altura = ValidarMedidaPositiva(altura, nameof(altura));
        }

        public override double CalcularArea() => Base * Altura;

        public override double CalcularPerimetro() => 2 * (Base + Altura);
    }
}
