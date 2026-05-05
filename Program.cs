namespace Universidade;

internal class Program
{
    // Armazenamento central
    static List<Estudante> estudantes = new List<Estudante>();
    static List<Docente> docentes = new List<Docente>();
    static List<UnidadeCurricular> unidadesCurriculares = new List<UnidadeCurricular>();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== SISTEMA DE GESTÃO DE UNIDADES CURRICULARES ===\n");

        bool sair = false;
        while (!sair)
        {
            Console.Clear();
            Console.WriteLine("==================== MENU PRINCIPAL ====================");
            Console.WriteLine("1 - Gerir Docentes");
            Console.WriteLine("2 - Gerir Estudantes");
            Console.WriteLine("3 - Gerir Unidades Curriculares");
            Console.WriteLine("4 - Inscrever Estudante em UC");
            Console.WriteLine("5 - Adicionar Avaliação a Estudante numa UC");
            Console.WriteLine("6 - Emitir Pauta de uma UC");
            Console.WriteLine("7 - Calcular Nota Final Individual");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            string opcao = Console.ReadLine() ?? "";
            switch (opcao)
            {
                case "1": GerirDocentes(); break;
                case "2": GerirEstudantes(); break;
                case "3": GerirUnidadesCurriculares(); break;
                case "4": InscreverEstudante(); break;
                case "5": AdicionarAvaliacao(); break;
                case "6": EmitirPauta(); break;
                case "7": CalcularNotaIndividual(); break;
                case "0": sair = true; break;
                default: Console.WriteLine("Opção inválida. Pressione qualquer tecla..."); Console.ReadKey(); break;
            }
        }
    }

    #region Docentes
    static void GerirDocentes()
    {
        Console.Clear();
        Console.WriteLine("--- GERIR DOCENTES ---");
        Console.WriteLine("1 - Adicionar Docente");
        Console.WriteLine("2 - Listar Docentes");
        Console.Write("Opção: ");
        string op = Console.ReadLine() ?? "";
        if (op == "1") AdicionarDocente();
        else if (op == "2") ListarDocentes();
        else Console.WriteLine("Opção inválida.");
        Console.WriteLine("\nPrima qualquer tecla...");
        Console.ReadKey();
    }

    static void AdicionarDocente()
    {
        Console.Clear();
        Console.Write("Nome: ");
        string nome = Console.ReadLine() ?? "";
        Console.Write("Idade: ");
        int idade = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Número de funcionário: ");
        string nf = Console.ReadLine() ?? "";
        Console.Write("Tipo (T - Titular / A - Assistente): ");
        string tipo = Console.ReadLine()?.ToUpper() ?? "";
        Docente d;
        if (tipo == "T")
            d = new Titular(nome, idade, nf);
        else
            d = new Assistente(nome, idade, nf);
        docentes.Add(d);
        Console.WriteLine($"Docente {nome} adicionado com sucesso!");
    }

    static void ListarDocentes()
    {
        Console.Clear();
        Console.WriteLine("--- LISTA DE DOCENTES ---");
        foreach (var d in docentes)
        {
            Console.WriteLine($"{d.Nome} ({d.ObterCategoria()}) - Nº {d.NumeroFuncionario}");
        }
        if (docentes.Count == 0) Console.WriteLine("Nenhum docente registado.");
    }
    #endregion

    #region Estudantes
    static void GerirEstudantes()
    {
        Console.Clear();
        Console.WriteLine("--- GERIR ESTUDANTES ---");
        Console.WriteLine("1 - Adicionar Estudante");
        Console.WriteLine("2 - Listar Estudantes");
        Console.Write("Opção: ");
        string op = Console.ReadLine() ?? "";
        if (op == "1") AdicionarEstudante();
        else if (op == "2") ListarEstudantes();
        else Console.WriteLine("Opção inválida.");
        Console.WriteLine("\nPrima qualquer tecla...");
        Console.ReadKey();
    }

    static void AdicionarEstudante()
    {
        Console.Clear();
        Console.Write("Nome: ");
        string nome = Console.ReadLine() ?? "";
        Console.Write("Idade: ");
        int idade = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Número de estudante: ");
        string nEst = Console.ReadLine() ?? "";
        Estudante e = new Estudante(nome, idade, nEst);
        estudantes.Add(e);
        Console.WriteLine($"Estudante {nome} adicionado com sucesso!");
    }

    static void ListarEstudantes()
    {
        Console.Clear();
        Console.WriteLine("--- LISTA DE ESTUDANTES ---");
        foreach (var e in estudantes)
            Console.WriteLine($"{e.Nome} - Nº {e.NumeroEstudante}");
        if (estudantes.Count == 0) Console.WriteLine("Nenhum estudante registado.");
    }
    #endregion

    #region Unidades Curriculares
    static void GerirUnidadesCurriculares()
    {
        Console.Clear();
        Console.WriteLine("--- GERIR UNIDADES CURRICULARES ---");
        Console.WriteLine("1 - Criar UC");
        Console.WriteLine("2 - Listar UCs");
        Console.Write("Opção: ");
        string op = Console.ReadLine() ?? "";
        if (op == "1") CriarUC();
        else if (op == "2") ListarUCs();
        else Console.WriteLine("Opção inválida.");
        Console.WriteLine("\nPrima qualquer tecla...");
        Console.ReadKey();
    }

    static void CriarUC()
    {
        Console.Clear();
        if (docentes.Count == 0)
        {
            Console.WriteLine("Não há docentes registados. Crie primeiro um docente.");
            return;
        }

        Console.Write("Nome da UC: ");
        string nome = Console.ReadLine() ?? "";
        Console.Write("Código: ");
        string codigo = Console.ReadLine() ?? "";

        Console.WriteLine("Escolha o docente responsável:");
        for (int i = 0; i < docentes.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {docentes[i].Nome} ({docentes[i].ObterCategoria()})");
        }
        int idx = int.Parse(Console.ReadLine() ?? "1") - 1;
        if (idx < 0 || idx >= docentes.Count) idx = 0;
        Docente resp = docentes[idx];

        UnidadeCurricular uc = new UnidadeCurricular(nome, codigo, resp);
        unidadesCurriculares.Add(uc);
        Console.WriteLine($"UC {nome} criada com sucesso!");
    }

    static void ListarUCs()
    {
        Console.Clear();
        Console.WriteLine("--- UNIDADES CURRICULARES ---");
        foreach (var uc in unidadesCurriculares)
        {
            Console.WriteLine($"{uc.Codigo} - {uc.Nome} (Docente: {uc.Responsavel.Nome}) | Inscritos: {uc.Estudantes.Count}");
        }
        if (unidadesCurriculares.Count == 0) Console.WriteLine("Nenhuma UC registada.");
    }
    #endregion

    #region Inscrições
    static void InscreverEstudante()
    {
        Console.Clear();
        if (estudantes.Count == 0 || unidadesCurriculares.Count == 0)
        {
            Console.WriteLine("É necessário ter pelo menos um estudante e uma UC.");
            return;
        }

        Console.WriteLine("--- INSCREVER ESTUDANTE EM UC ---");
        Console.WriteLine("Selecione o estudante:");
        for (int i = 0; i < estudantes.Count; i++)
            Console.WriteLine($"{i + 1} - {estudantes[i].Nome} (Nº {estudantes[i].NumeroEstudante})");
        int idxEst = int.Parse(Console.ReadLine() ?? "1") - 1;
        if (idxEst < 0 || idxEst >= estudantes.Count) idxEst = 0;
        Estudante e = estudantes[idxEst];

        Console.WriteLine("Selecione a UC:");
        for (int i = 0; i < unidadesCurriculares.Count; i++)
            Console.WriteLine($"{i + 1} - {unidadesCurriculares[i].Nome} ({unidadesCurriculares[i].Codigo})");
        int idxUc = int.Parse(Console.ReadLine() ?? "1") - 1;
        if (idxUc < 0 || idxUc >= unidadesCurriculares.Count) idxUc = 0;
        UnidadeCurricular uc = unidadesCurriculares[idxUc];

        uc.InscreverEstudante(e);
        Console.WriteLine($"Estudante {e.Nome} inscrito em {uc.Nome} com sucesso.");
    }
    #endregion

    #region Avaliações
    static void AdicionarAvaliacao()
    {
        Console.Clear();
        if (unidadesCurriculares.Count == 0)
        {
            Console.WriteLine("Não há UCs registadas.");
            return;
        }

        Console.WriteLine("Selecione a UC:");
        for (int i = 0; i < unidadesCurriculares.Count; i++)
            Console.WriteLine($"{i + 1} - {unidadesCurriculares[i].Nome}");
        int idxUc = int.Parse(Console.ReadLine() ?? "1") - 1;
        if (idxUc < 0 || idxUc >= unidadesCurriculares.Count) idxUc = 0;
        UnidadeCurricular uc = unidadesCurriculares[idxUc];

        if (uc.Estudantes.Count == 0)
        {
            Console.WriteLine("Esta UC não tem estudantes inscritos.");
            return;
        }

        Console.WriteLine("Selecione o estudante:");
        for (int i = 0; i < uc.Estudantes.Count; i++)
            Console.WriteLine($"{i + 1} - {uc.Estudantes[i].Nome}");
        int idxEst = int.Parse(Console.ReadLine() ?? "1") - 1;
        if (idxEst < 0 || idxEst >= uc.Estudantes.Count) idxEst = 0;
        Estudante e = uc.Estudantes[idxEst];

        Console.WriteLine("Tipo de avaliação: 1-Teste (30%)  2-Projeto (20%)  3-Exame Final (50%)");
        string tipo = Console.ReadLine() ?? "";
        Console.Write("Nota (0 a 20): ");
        double nota = double.Parse(Console.ReadLine() ?? "0");

        Avaliacao av = null;
        if (tipo == "1") av = new Teste(nota, e);
        else if (tipo == "2") av = new Projeto(nota, e);
        else if (tipo == "3") av = new ExameFinal(nota, e);
        else
        {
            Console.WriteLine("Tipo inválido.");
            return;
        }

        try
        {
            uc.AdicionarAvaliacao(av);
            Console.WriteLine("Avaliação adicionada com sucesso!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
    }
    #endregion

    #region Pauta e Nota Individual
    static void EmitirPauta()
    {
        Console.Clear();
        if (unidadesCurriculares.Count == 0)
        {
            Console.WriteLine("Não há UCs registadas.");
            return;
        }

        Console.WriteLine("Selecione a UC para emitir pauta:");
        for (int i = 0; i < unidadesCurriculares.Count; i++)
            Console.WriteLine($"{i + 1} - {unidadesCurriculares[i].Nome}");
        int idx = int.Parse(Console.ReadLine() ?? "1") - 1;
        if (idx < 0 || idx >= unidadesCurriculares.Count) idx = 0;
        UnidadeCurricular uc = unidadesCurriculares[idx];
        uc.EmitirPauta();

        Console.WriteLine("\nPrima qualquer tecla para continuar...");
        Console.ReadKey();
    }

    static void CalcularNotaIndividual()
    {
        Console.Clear();
        if (unidadesCurriculares.Count == 0)
        {
            Console.WriteLine("Não há UCs registadas.");
            return;
        }

        Console.WriteLine("Selecione a UC:");
        for (int i = 0; i < unidadesCurriculares.Count; i++)
            Console.WriteLine($"{i + 1} - {unidadesCurriculares[i].Nome}");
        int idxUc = int.Parse(Console.ReadLine() ?? "1") - 1;
        if (idxUc < 0 || idxUc >= unidadesCurriculares.Count) idxUc = 0;
        UnidadeCurricular uc = unidadesCurriculares[idxUc];

        if (uc.Estudantes.Count == 0)
        {
            Console.WriteLine("UC sem estudantes inscritos.");
            return;
        }

        Console.WriteLine("Selecione o estudante:");
        for (int i = 0; i < uc.Estudantes.Count; i++)
            Console.WriteLine($"{i + 1} - {uc.Estudantes[i].Nome}");
        int idxEst = int.Parse(Console.ReadLine() ?? "1") - 1;
        if (idxEst < 0 || idxEst >= uc.Estudantes.Count) idxEst = 0;
        Estudante e = uc.Estudantes[idxEst];

        double nota = uc.CalcularNotaFinal(e);
        Console.WriteLine($"Estudante: {e.Nome}");
        Console.WriteLine($"Nota final em {uc.Nome}: {nota:F2}");
    }
    #endregion
}