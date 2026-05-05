namespace Universidade;

public class Teste : Avaliacao
{
    public Teste(double nota, Estudante estudante) : base(nota, estudante) { }

    public override double ObterPeso() => 0.3; // peso 30%
}