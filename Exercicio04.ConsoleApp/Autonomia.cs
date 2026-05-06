/*
Formula A = D / C
A = Consumo de Combustível por Km
D = Distância percorrida
C = Consumo de Combustível
*/
namespace Exercicio04.ConsoleApp;

public class Autonomia
{
    public decimal KmInicial;
    public decimal KmFinal;
    public decimal LitrosConsumidos;
    public decimal ObterAutonomia()
    {
        decimal distanciaPercorrida = KmFinal - KmInicial;
        decimal autonomia = distanciaPercorrida / LitrosConsumidos;
        return Math.Abs(autonomia);
    }
}
