public class TarefaDeRedacao : Tarefa
{
    private string _titulo;

    public TarefaDeRedacao(string titulo, string nomeEstudante, string topico) : base(nomeEstudante, topico)
    {
        _titulo = titulo;
    }

    public string ObterInformacoesDaRedacao()
    {
        return $"{base.ObterResumo()}\n{_titulo}, por {base._nomeEstudante}";
    }
}