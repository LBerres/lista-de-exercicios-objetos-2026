/*  Crie um programa para converter a temperatura da escala Celsius para a escala Fahrenheit
    Fórmula de conversão é: F = (C * 9/5) + 32
*/
using Exercicio06.ConsoleApp;

TemperaturaCelsius celsius = new TemperaturaCelsius();
celsius.graus = 30;

TemperaturaFahrenheit fahrenheit = celsius.ConverterParaFahrenheit();

Console.WriteLine($"A Conversão de {celsius.graus:F1} ºC Resultou em: {fahrenheit.graus:F1} ºF");