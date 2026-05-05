namespace Universidade;

public class Estudante : Pessoa
{
    public string NumeroEstudante { get; set; }

    public Estudante(string nome, int idade, string numeroEstudante)
        : base(nome, idade)
    {
        NumeroEstudante = numeroEstudante;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Nº {NumeroEstudante}";
    }
}