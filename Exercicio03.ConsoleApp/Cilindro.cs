//Formula: V = π * r² * h
namespace Exercicio03.ConsoleApp;

public class Cilindro
{
    public decimal Raio;
    public decimal Altura;
    public decimal Pi = 3.14m;
    public decimal ObterVolume()
    {
        decimal volume = Pi * Raio * Raio * Altura;
        return volume;
    }
}
