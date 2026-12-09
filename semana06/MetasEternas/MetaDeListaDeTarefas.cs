public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas;
    private int _total;
    private int _bonus;

    public MetaDeListaDeTarefas(
        string nome,
        string descricao,
        string pontos,
        int total,
        int concluidas,
        int bonus)
        : base(nome, descricao, pontos)
    {
        {
            if (total <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(total), "O total deve ser maior que zero.");
            }

            if (concluidas < 0 || concluidas > total)
            {
                throw new ArgumentOutOfRangeException(nameof(concluidas), "O progresso está inválido.");
            }

            _total = total;
            _concluidas = concluidas;
            _bonus = bonus;
        }
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida())
        {
            return 0;
        }

        _concluidas++;
        int pontosGanhos = ObterValorDosPontos();

        if (EstaConcluida())
        {
            pontosGanhos += _bonus;
        }

        return pontosGanhos;
    }

    public override bool EstaConcluida()
    {
        return _concluidas >= _total;
    }

    public override string ObterDetalhesEmTexto()
    {
        string marcador = EstaConcluida() ? "[X]" : "[ ]";
        return $"{marcador} {ObterDetalhesBaseEmTexto()} - Completada {_concluidas}/{_total} vezes";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return string.Join(
            '|',
            "LISTA",
            ObterNome(),
            ObterDescricao(),
            ObterPontos(),
            _total,
            _concluidas,
            _bonus);
    }
}
