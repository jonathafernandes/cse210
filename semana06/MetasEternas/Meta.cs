public abstract class Meta
{
    private string _nome;
    private string _descricao;
    private string _pontos;

    protected Meta(string nome, string descricao, string pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public abstract int RegistrarEvento();

    public abstract bool EstaConcluida();

    public abstract string ObterDetalhesEmTexto();

    public abstract string ObterRepresentacaoEmTexto();

    public string ObterNome()
    {
        return _nome;
    }

    public string ObterDescricao()
    {
        return _descricao;
    }

    public string ObterPontos()
    {
        return _pontos;
    }

    protected int ObterValorDosPontos()
    {
        return int.Parse(_pontos);
    }

    protected string ObterDetalhesBaseEmTexto()
    {
        return $"{ObterNome()} - {ObterDescricao()} ({ObterPontos()} pontos)";
    }

    public static Meta CriarAPartirDaRepresentacao(string representacao)
    {
        string[] partes = representacao.Split('|');

        if (partes.Length == 0)
        {
            throw new FormatException("A representação da meta está vazia.");
        }

        string tipo = partes[0];

        switch (tipo)
        {
            case "SIMPLES":
                ValidarQuantidadeDePartes(partes, 5);
                return new MetaSimples(
                    partes[1],
                    partes[2],
                    partes[3],
                    bool.Parse(partes[4]));

            case "ETERNA":
                ValidarQuantidadeDePartes(partes, 4);
                return new MetaEterna(
                    partes[1],
                    partes[2],
                    partes[3]);

            case "LISTA":
                ValidarQuantidadeDePartes(partes, 7);
                return new MetaDeListaDeTarefas(
                    partes[1],
                    partes[2],
                    partes[3],
                    int.Parse(partes[4]),
                    int.Parse(partes[5]),
                    int.Parse(partes[6]));

            default:
                throw new FormatException($"Tipo de meta desconhecido: {tipo}.");
        }
    }

    private static void ValidarQuantidadeDePartes(string[] partes, int quantidadeEsperada)
    {
        if (partes.Length != quantidadeEsperada)
        {
            throw new FormatException("A representação da meta possui dados incompletos.");
        }
    }
}
