namespace Universidade;

public abstract class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }

    protected Pessoa(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }

    public override string ToString()
    {
        return $"{Nome} ({Idade} anos)";
    }
}