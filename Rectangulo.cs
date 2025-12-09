// Clase Rectangulo
public class Rectangulo
{
    private double ancho;  // Dato primitivo encapsulado
    private double alto;   // Dato primitivo encapsulado

    // Constructor que recibe ancho y alto
    public Rectangulo(double ancho, double alto)
    {
        this.ancho = ancho;
        this.alto = alto;
    }

    // Calcula el área del rectángulo (ancho * alto)
    public double CalcularArea()
    {
        return ancho * alto;
    }

    // Calcula el perímetro del rectángulo (2*(ancho + alto))
    public double CalcularPerimetro()
    {
        return 2 * (ancho + alto);
    }
}
