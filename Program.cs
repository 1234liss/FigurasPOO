using System;

class Program
{
    static void Main(string[] args)
    {
        // Crear un círculo con radio 5
        Circulo c = new Circulo(5);

        // Crear un rectángulo con ancho 4 y alto 6
        Rectangulo r = new Rectangulo(4, 6);

        // Mostrar resultados en consola
        Console.WriteLine("Área del círculo: " + c.CalcularArea());
        Console.WriteLine("Perímetro del círculo: " + c.CalcularPerimetro());

        Console.WriteLine("Área del rectángulo: " + r.CalcularArea());
        Console.WriteLine("Perímetro del rectángulo: " + r.CalcularPerimetro());
    }
}
