/* 
    Crie um programa para calcular o volume de uma caixa retangular
    multiplique o comprimento, a largura e a altura: V = C * L * A).
    Exemplo: Comprimento = 50cm, Largura = 30cm, Altura = 20cm
    O Volume da Caixa Retangular é: 30000.00cm³
*/
using System;
using Exercicio01.ConsoleApp;

CaixaRetangular caixa = new CaixaRetangular();
caixa.Comprimento = 50;
caixa.Largura = 30;
caixa.Altura = 20;

decimal volume = caixa.ObterVolume();
Console.WriteLine($"O Volume da Caixa Retangular é: {volume.ToString("F2")} cm³");