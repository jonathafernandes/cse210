public class TarefaDeMatematica : Tarefa
{
	private string _capitulo;
	private string _problemas;

	public TarefaDeMatematica(string capitulo, string problemas, string nomeEstudante, string topico) : base(nomeEstudante, topico)
	{
		_capitulo = capitulo;
		_problemas = problemas;
	}

	public string ObterListaDeTarefas()
	{
		return $"{base.ObterResumo()}\nCapítulo {_capitulo}\nProblemas {_problemas}";
	}
}
