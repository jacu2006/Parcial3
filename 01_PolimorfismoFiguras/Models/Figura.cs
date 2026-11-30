namespace PolimorfismoFiguras.Models
{
    
    // Clase base abstracta que define el contrato común para todas las figuras geométricas.
    public abstract class Figura
    {
        // Nombre de la figura geométrica obtenido a partir del tipo concreto.
        public virtual string Nombre => GetType().Name;

        // Calcula el área de la figura.
        public abstract double CalcularArea();

        // Calcula el perímetro de la figura.
        public abstract double CalcularPerimetro();

        // Valida que una dimensión geométrica sea estrictamente positiva.
        protected static double ValidarMedidaPositiva(double valor, string nombreParametro)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(valor, nombreParametro);
            return valor;
        }
    }
}
