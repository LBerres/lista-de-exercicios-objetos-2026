// V= PI * R² * A

namespace Exercicio08.ConsoleApp;

public class Lata
{
    public double Raio;
    public double Altura;

    public double CalcularVolume()
    {
        return Math.PI * (Raio * Raio) * Altura;
    }
}
