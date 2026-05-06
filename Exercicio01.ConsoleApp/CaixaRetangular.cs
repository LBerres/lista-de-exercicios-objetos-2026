namespace Exercicio01.ConsoleApp;

using System;
using System.ComponentModel;

public class CaixaRetangular
{
    public decimal Comprimento;
    public decimal Largura;
    public decimal Altura;
    public decimal ObterVolume()
    {
        decimal volume = Comprimento * Largura * Altura;
        return volume;
    }
}


