public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(string nome, string descricao, string pontos, bool estaConcluida)
        : base(nome, descricao, pontos)
    {
        _estaConcluida = estaConcluida;
    }

    public override int RegistrarEvento()
    {
        if (_estaConcluida)
        {
            return 0;
        }

        _estaConcluida = true;
        return ObterValorDosPontos();
    }

    public override bool EstaConcluida()
    {
        return _estaConcluida;
    }

    public override string ObterDetalhesEmTexto()
    {
        string marcador = EstaConcluida() ? "[X]" : "[ ]";
        return $"{marcador} {ObterDetalhesBaseEmTexto()}";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return string.Join(
            '|',
            "SIMPLES",
            ObterNome(),
            ObterDescricao(),
            ObterPontos(),
            EstaConcluida());
    }
}
