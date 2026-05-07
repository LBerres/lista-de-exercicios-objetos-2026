/*     H = 2*A*B / (A + B)
  Onde A e B são as notas do aluno.
*/

namespace Exercicio09.ConsoleApp;

public class Notas
{
    public double NotaA;
    public double NotaB;
    public double CalcularMediaHarmonica()
    {
        double mediaHarmonica = (2 * NotaA * NotaB) / (NotaA + NotaB);
        return mediaHarmonica;
    }
}
