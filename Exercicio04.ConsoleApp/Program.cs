/*
Crie um programa para calcular o consumo de combustível por Km. Deverá ser
informado a kilometragem Inicial e Final do Percurso do Veículo. Deverá ser
informado o Consumo de Combustível.
Formula A = D / C
A = Consumo de Combustível por Km
D = Distância percorrida
C = Consumo de Combustível
*/
using Exercicio04.ConsoleApp;

Autonomia consumo = new Autonomia();
consumo.KmInicial = 500;
consumo.KmFinal = 950;
consumo.LitrosConsumidos = 30;
Console.WriteLine($"Consumo de Combustível por Km: {consumo.ObterAutonomia()} Km/L");