public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private int _pontos;

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontos = 0;
    }

    public void Iniciar()
    {
        bool continuar = true;

        while (continuar)
        {
            ExibirInfoJogador();
            Console.WriteLine();
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Criar uma nova meta");
            Console.WriteLine("2. Listar metas");
            Console.WriteLine("3. Registrar evento");
            Console.WriteLine("4. Salvar metas");
            Console.WriteLine("5. Carregar metas");
            Console.WriteLine("6. Sair");

            int opcao = LerInteiro("Escolha uma opção: ");
            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    CriarMeta();
                    break;
                case 2:
                    ListarDetalhesDasMetas();
                    break;
                case 3:
                    RegistrarEvento();
                    break;
                case 4:
                    SalvarMetas();
                    break;
                case 5:
                    CarregarMetas();
                    break;
                case 6:
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (continuar)
            {
                Console.WriteLine("\nPressione Enter para continuar...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }

    public void ExibirInfoJogador()
    {
        Console.WriteLine($"Pontuação: {_pontos}");
    }

    public void ListarNomesDasMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterNome()}");
        }
    }

    public void ListarDetalhesDasMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
    }

    public void CriarMeta()
    {
        Console.WriteLine("Tipos de meta:");
        Console.WriteLine("1. Meta simples");
        Console.WriteLine("2. Meta eterna");
        Console.WriteLine("3. Meta de lista de tarefas");

        int tipo = LerInteiro("Escolha o tipo: ");
        string nome = LerTextoObrigatorio("Nome: ");
        string descricao = LerTextoObrigatorio("Descrição: ");
        string pontos = LerPontos("Pontos por evento: ");

        switch (tipo)
        {
            case 1:
                _metas.Add(new MetaSimples(nome, descricao, pontos, false));
                break;
            case 2:
                _metas.Add(new MetaEterna(nome, descricao, pontos));
                break;
            case 3:
                int total = LerInteiroPositivo("Quantidade necessária: ");
                int bonus = LerInteiroNaoNegativo("Bônus ao concluir: ");
                _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, 0, bonus));
                break;
            default:
                Console.WriteLine("Tipo de meta inválido. A meta não foi criada.");
                return;
        }

        Console.WriteLine("Meta criada com sucesso!");
    }

    public void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Crie uma meta antes de registrar um evento.");
            return;
        }

        ListarNomesDasMetas();
        int indice = LerInteiro("Qual meta foi realizada? ") - 1;

        if (indice < 0 || indice >= _metas.Count)
        {
            Console.WriteLine("Meta inválida.");
            return;
        }

        int pontosGanhos = _metas[indice].RegistrarEvento();
        _pontos += pontosGanhos;

        if (pontosGanhos == 0)
        {
            Console.WriteLine("Nenhum ponto foi concedido. Essa meta já estava concluída.");
        }
        else
        {
            Console.WriteLine($"Você ganhou {pontosGanhos} pontos!");
        }
    }

    public void SalvarMetas()
    {
        string caminho = LerTextoObrigatorio("Nome do arquivo para salvar: ");
        SalvarMetas(caminho);
    }

    public void SalvarMetas(string caminho)
    {
        List<string> linhas = new List<string> { $"PONTOS|{_pontos}" };

        foreach (Meta meta in _metas)
        {
            linhas.Add(meta.ObterRepresentacaoEmTexto());
        }

        File.WriteAllLines(caminho, linhas);
        Console.WriteLine("Metas salvas com sucesso.");
    }

    public void CarregarMetas()
    {
        string caminho = LerTextoObrigatorio("Nome do arquivo para carregar: ");
        CarregarMetas(caminho);
    }

    public void CarregarMetas(string caminho)
    {
        if (!File.Exists(caminho))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        try
        {
            string[] linhas = File.ReadAllLines(caminho);

            if (linhas.Length == 0 || !linhas[0].StartsWith("PONTOS|"))
            {
                throw new FormatException("O arquivo não possui um cabeçalho de pontuação válido.");
            }

            int pontosCarregados = int.Parse(linhas[0].Split('|')[1]);
            List<Meta> metasCarregadas = new List<Meta>();

            for (int i = 1; i < linhas.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(linhas[i]))
                {
                    metasCarregadas.Add(Meta.CriarAPartirDaRepresentacao(linhas[i]));
                }
            }

            _pontos = pontosCarregados;
            _metas = metasCarregadas;
            Console.WriteLine("Metas carregadas com sucesso.");
        }
        catch (Exception erro) when (erro is FormatException || erro is IOException || erro is IndexOutOfRangeException)
        {
            Console.WriteLine($"Não foi possível carregar o arquivo: {erro.Message}");
        }
    }

    private static string LerTextoObrigatorio(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string texto = Console.ReadLine() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(texto))
            {
                return texto.Trim();
            }

            Console.WriteLine("Digite um valor válido.");
        }
    }

    private static int LerInteiro(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);

            if (int.TryParse(Console.ReadLine(), out int valor))
            {
                return valor;
            }

            Console.WriteLine("Digite um número inteiro válido.");
        }
    }

    private static int LerInteiroPositivo(string mensagem)
    {
        while (true)
        {
            int valor = LerInteiro(mensagem);

            if (valor > 0)
            {
                return valor;
            }

            Console.WriteLine("O valor deve ser maior que zero.");
        }
    }

    private static int LerInteiroNaoNegativo(string mensagem)
    {
        while (true)
        {
            int valor = LerInteiro(mensagem);

            if (valor >= 0)
            {
                return valor;
            }

            Console.WriteLine("O valor não pode ser negativo.");
        }
    }

    private static string LerPontos(string mensagem)
    {
        while (true)
        {
            string texto = LerTextoObrigatorio(mensagem);

            if (int.TryParse(texto, out int pontos) && pontos >= 0)
            {
                return texto;
            }

            Console.WriteLine("Digite uma quantidade de pontos inteira e não negativa.");
        }
    }
}
