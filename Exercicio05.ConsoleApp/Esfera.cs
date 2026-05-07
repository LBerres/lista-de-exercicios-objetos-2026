// Formula: V = 4/3 * π * r³
using System.Text;

namespace Exercicio05.ConsoleApp;

public class Esfera
{
    public decimal Raio;
    public decimal PI = 3.14m;
    public decimal ObterVolume()
    {
        return (4m / 3m) * PI * (Raio * Raio * Raio);
    }
}
