/*
Crie um programa para converter a temperatura de graus Fahrenheit para graus Celsius
A fórmula para conversão é: C = (F - 32) * 5 / 9
*/
using Exercicio02.ConsoleApp;

TemperaturaFahrenheit fahrenheit = new TemperaturaFahrenheit();
fahrenheit.graus = 100;

TemperaturaCelsius celsius = fahrenheit.ConverterParaCelsius();

Console.WriteLine($"A conversão de {fahrenheit.graus:F1} ºF resultou em: {celsius.graus:F1} ºC");