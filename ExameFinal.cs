namespace Universidade;

public class ExameFinal : Avaliacao
{
    public ExameFinal(double nota, Estudante estudante) : base(nota, estudante) { }

    public override double ObterPeso() => 0.5; // peso 50%
}