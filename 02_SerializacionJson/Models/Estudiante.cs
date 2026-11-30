namespace SerializacionJson.Models
{
    // Modelo que representa los datos básicos de un estudiante para su serialización en JSON.
    public sealed record Estudiante(string Nombre, int Edad, string Carrera);
}
