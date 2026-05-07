/*
    Crie um programa para calcular o volume de uma esfera
    Formula: V = 4/3 * π * r³
*/
using Exercicio05.ConsoleApp;

Esfera esfera = new Esfera();
esfera.Raio = 11;
Console.WriteLine($"Volume da Esfera: {esfera.ObterVolume():F2} cm³");