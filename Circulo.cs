// Clase Circulo
public class Circulo
{
    private double radio; // Dato primitivo encapsulado dentro de la clase

    // Constructor que recibe el radio
    public Circulo(double radio)
    {
        this.radio = radio;
    }

    // CalcularArea es una función que devuelve un valor double.
    // Calcula el área del círculo utilizando la fórmula PI * radio^2.
    public double CalcularArea()
    {
        return Math.PI * radio * radio;
    }

    // Calcula el perímetro del círculo (2 * PI * radio)
    public double CalcularPerimetro()
    {
        return 2 * Math.PI * radio;
    }
}
