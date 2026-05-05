namespace Universidade;

public class Projeto : Avaliacao
{
    public Projeto(double nota, Estudante estudante) : base(nota, estudante) { }

    public override double ObterPeso() => 0.2; // peso 20%
}