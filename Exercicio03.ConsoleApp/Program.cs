/*
    Crie um programa para calcular o volume de um Cilindro
    Formula: V = π * r² * h
*/
using Exercicio03.ConsoleApp;

Cilindro volume = new Cilindro();
volume.Raio = 3;
volume.Altura = 10;
Console.WriteLine($"Volume do Cilindro: {volume.ObterVolume()}");