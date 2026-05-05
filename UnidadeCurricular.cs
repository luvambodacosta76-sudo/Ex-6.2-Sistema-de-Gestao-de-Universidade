namespace Universidade;

public class UnidadeCurricular : IAvaliavel
{
    public string Nome { get; set; }
    public string Codigo { get; set; }
    public Docente Responsavel { get; set; }

    // Agregação: lista de estudantes (existem independentemente)
    private List<Estudante> estudantes = new List<Estudante>();
    public IReadOnlyList<Estudante> Estudantes => estudantes;

    // Composição: lista de avaliações (são destruídas com a UC)
    private List<Avaliacao> avaliacoes = new List<Avaliacao>();
    public IReadOnlyList<Avaliacao> Avaliacoes => avaliacoes;

    public UnidadeCurricular(string nome, string codigo, Docente responsavel)
    {
        Nome = nome;
        Codigo = codigo;
        Responsavel = responsavel;
    }

    public void InscreverEstudante(Estudante estudante)
    {
        if (!estudantes.Contains(estudante))
            estudantes.Add(estudante);
    }

    public void AdicionarAvaliacao(Avaliacao avaliacao)
    {
        // Só permite avaliações de estudantes inscritos
        if (estudantes.Contains(avaliacao.Estudante))
            avaliacoes.Add(avaliacao);
        else
            throw new ArgumentException("Estudante não está inscrito nesta UC.");
    }

    // Implementação da interface IAvaliavel
    public double CalcularNotaFinal(Estudante estudante)
    {
        var avals = avaliacoes.Where(a => a.Estudante == estudante).ToList();
        if (avals.Count == 0) return 0;

        double somaPonderada = 0;
        double somaPesos = 0;

        foreach (var av in avals)
        {
            double peso = av.ObterPeso();
            somaPonderada += av.Nota * peso;
            somaPesos += peso;
        }

        return somaPesos > 0 ? somaPonderada / somaPesos : 0;
    }

    // Método que produz a pauta ordenada por nota final (decrescente)
    public void EmitirPauta()
    {
        Console.WriteLine($"\n========== PAUTA - {Nome} ({Codigo}) ==========");
        Console.WriteLine($"Docente: {Responsavel.Nome} ({Responsavel.ObterCategoria()})");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"{"Estudante",-30} {"Nota Final",10}");
        Console.WriteLine("--------------------------------------------------");

        var resultados = estudantes
            .Select(e => new { Estudante = e, Nota = CalcularNotaFinal(e) })
            .OrderByDescending(x => x.Nota)
            .ToList();

        foreach (var item in resultados)
        {
            Console.WriteLine($"{item.Estudante.Nome,-30} {item.Nota,10:F2}");
        }

        Console.WriteLine("==================================================\n");
    }
}