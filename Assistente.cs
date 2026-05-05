namespace Universidade;

public class Assistente : Docente
{
    public Assistente(string nome, int idade, string numeroFuncionario)
        : base(nome, idade, numeroFuncionario) { }

    public override string ObterCategoria() => "Docente Assistente";
}