using System.Text;
using Newtonsoft.Json;
using SerializacionJson.Models;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Serialización de Objeto a JSON (Newtonsoft.Json) ===");

var estudiante = new Estudiante(
    Nombre: "Javier Acuña",
    Edad: 20,
    Carrera: "Ingenieria en Sistemas y Computacion"
);

string jsonResultado = JsonConvert.SerializeObject(estudiante);

Console.WriteLine("\nResultado JSON:");
Console.WriteLine(jsonResultado);
