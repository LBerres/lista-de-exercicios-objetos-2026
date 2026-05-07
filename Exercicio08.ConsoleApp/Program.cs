/*
    Crie um programa para calcular o volume de uma lata de óleo
*/
using Exercicio08.ConsoleApp;

Lata volumeLata = new Lata();
volumeLata.Raio = 4;
volumeLata.Altura = 18;
Console.WriteLine($"Volume da Lata: {volumeLata.CalcularVolume():F2} cm³");