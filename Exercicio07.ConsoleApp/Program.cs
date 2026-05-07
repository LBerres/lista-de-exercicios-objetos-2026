/*
    Crie um programa para calcular o salário total de um vendedor. Deverá ser
    informado o salário base e o total de vendas. A comissão é calculada com um
    percentual (informado pelo usuário) sobre o total de vendas.

    Exemplo: Salário Base = R$ 1500, Total de Vendas = R$ 20000, Percentual de Comissão = 8%
             Salário Total = R$ 1500 + (R$ 20000 * 0.08) = R$ 3.100,00
*/
using Exercicio07.ConsoleApp;

RendaTotal rendaTotal = new RendaTotal();
rendaTotal.salarioBase = 1500;
rendaTotal.totalVendas = 20000;
rendaTotal.percentualComissao = 0.08;
Console.WriteLine($"Salário Total: R$ {rendaTotal.CalcularSalarioTotal():F2}");