/*
        Salário Total = Salário Base + (Total de Vendas * Percentual de Comissão)
                                Fórmula: R = SB + (TV * PC)
*/
namespace Exercicio07.ConsoleApp;

public class RendaTotal
{
    public double salarioBase;
    public double totalVendas;
    public double percentualComissao;
    public double CalcularSalarioTotal()
    {
        return salarioBase + (totalVendas * percentualComissao);
    }
}
