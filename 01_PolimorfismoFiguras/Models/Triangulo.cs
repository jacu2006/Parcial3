namespace PolimorfismoFiguras.Models
{
    // Representa un triángulo definido por sus tres lados mediante la fórmula de Herón.
    public sealed class Triangulo : Figura
    {
        public double LadoA { get; }
        public double LadoB { get; }
        public double LadoC { get; }

        public Triangulo(double ladoA, double ladoB, double ladoC)
        {
            LadoA = ValidarMedidaPositiva(ladoA, nameof(ladoA));
            LadoB = ValidarMedidaPositiva(ladoB, nameof(ladoB));
            LadoC = ValidarMedidaPositiva(ladoC, nameof(ladoC));

            if (LadoA + LadoB <= LadoC || LadoA + LadoC <= LadoB || LadoB + LadoC <= LadoA)
            {
                throw new ArgumentException("Las medidas indicadas no cumplen la desigualdad triangular.");
            }
        }

        public override double CalcularArea()
        {
            double semiperimetro = CalcularPerimetro() / 2.0;
            return Math.Sqrt(
                semiperimetro
                * (semiperimetro - LadoA)
                * (semiperimetro - LadoB)
                * (semiperimetro - LadoC));
        }

        public override double CalcularPerimetro() => LadoA + LadoB + LadoC;
    }
}
