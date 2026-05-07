/*
    Crie um programa para calcular a média harmônica das notas de um aluno
    A média harmônica é calculada usando a fórmula:
    H = 2*A*B / (A + B)
    Onde A e B são as notas do aluno.
*/
using Exercicio09.ConsoleApp;

Notas media = new Notas();
media.NotaA = 8.0;
media.NotaB = 6.0;
Console.WriteLine($"Média Harmônica: {media.CalcularMediaHarmonica():F2}");