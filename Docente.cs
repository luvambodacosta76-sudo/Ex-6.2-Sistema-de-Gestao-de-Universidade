namespace Universidade;

public abstract class Docente : Pessoa
{
    public string NumeroFuncionario { get; set; }

    protected Docente(string nome, int idade, string numeroFuncionario)
        : base(nome, idade)
    {
        NumeroFuncionario = numeroFuncionario;
    }

    public abstract string ObterCategoria();
}