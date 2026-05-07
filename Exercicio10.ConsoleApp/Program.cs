/*
    Crie um programa para calcular a média ponderada de duas provas realizadas
    por um aluno.
*/
using Exercicio10.ConsoleApp;

Notas media = new Notas();
media.nota1 = 7.0;
media.peso1 = 2.0;
media.nota2 = 8.0;
media.peso2 = 3.0;
Console.WriteLine($"A Média Ponderada é: {media.CalcularMediaPonderada()}");