public class MetaEterna : Meta
{
    public MetaEterna(string nome, string descricao, string pontos)
        : base(nome, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        return ObterValorDosPontos();
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterDetalhesEmTexto()
    {
        return $"[ ] {ObterDetalhesBaseEmTexto()} (meta eterna)";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return string.Join(
            '|',
            "ETERNA",
            ObterNome(),
            ObterDescricao(),
            ObterPontos());
    }
}
