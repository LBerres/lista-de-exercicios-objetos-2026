/*
    Fórmula da média ponderada: (nota1 * peso1 + nota2 * peso2) / (peso1 + peso2)
*/
namespace Exercicio10.ConsoleApp;

public class Notas
{
    public double nota1;
    public double nota2;
    public double peso1;
    public double peso2;
    public double CalcularMediaPonderada()
    {
        double mediaPonderada = (nota1 * peso1 + nota2 * peso2) / (peso1 + peso2);
        return mediaPonderada;
    }
}
