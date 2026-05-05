namespace Universidade;

public class Titular : Docente
{
    public Titular(string nome, int idade, string numeroFuncionario)
        : base(nome, idade, numeroFuncionario) { }

    public override string ObterCategoria() => "Docente Titular";
}