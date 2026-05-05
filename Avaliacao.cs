namespace Universidade;

public abstract class Avaliacao
{
    public double Nota { get; set; }
    public Estudante Estudante { get; set; }
    public DateTime Data { get; set; }

    protected Avaliacao(double nota, Estudante estudante)
    {
        Nota = nota;
        Estudante = estudante;
        Data = DateTime.Now;
    }

    // Cada tipo de avaliação tem um peso diferente
    public abstract double ObterPeso();
}