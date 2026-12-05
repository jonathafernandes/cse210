public class Atividade
{
    private string _nome;
    private string _descricao;
    private int _duracao;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public void ExibirMensagemInicial()
    {
        Console.WriteLine($"Bem-vindo(a) à atividade de {_nome}.");
        Console.WriteLine(_descricao);

        do
        {
            Console.Write("Por quanto tempo, em segundos, você gostaria que sua sessão durasse? ");
        }
        while (!int.TryParse(Console.ReadLine(), out _duracao) || _duracao <= 0);

        Console.WriteLine("Prepare-se para começar...");
        ExibirProgresso(2);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine("Muito bem!");
        Console.WriteLine($"Você completou {_duracao} segundos da {_nome}.");
        ExibirProgresso(2);
    }

    public void ExibirProgresso(int segundos)
    {
        string[] animacao = { "|", "/", "-", "\\" };
        DateTime fim = DateTime.Now.AddSeconds(segundos);
        int indice = 0;

        while (DateTime.Now < fim)
        {
            Console.Write($"\r{animacao[indice]}");
            indice = (indice + 1) % animacao.Length;
            Thread.Sleep(250);
        }

        Console.Write("\r \r");
        Console.WriteLine();
    }

    public void ExibirContagemRegressiva(int segundos)
    {
        for (int contador = segundos; contador > 0; contador--)
        {
            Console.Write($"{contador} ");
            Thread.Sleep(1000);
        }

        Console.WriteLine();
    }

    public int ObterDuracao()
    {
        return _duracao;
    }
}
