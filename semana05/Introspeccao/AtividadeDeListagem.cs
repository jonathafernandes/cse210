public class AtividadeDeListagem : Atividade
{
	private int _contador;
	private List<string> _perguntas;
	private Random _aleatorio;

	public AtividadeDeListagem(string nome, string descricao) : base(nome, descricao)
	{
		_contador = 0;
		_aleatorio = new Random();
		_perguntas = new List<string>
		{
			"Quem são as pessoas que você aprecia?",
			"Quais são seus pontos fortes pessoais?",
			"Quem são as pessoas que você ajudou esta semana?",
			"Quando você sentiu o Espírito Santo neste mês?",
			"Quem são alguns dos seus heróis pessoais?"
		};
	}

	public void Executar()
	{
		ExibirMensagemInicial();

		Console.WriteLine("Liste o máximo de respostas que conseguir para a seguinte pergunta:");
		Console.WriteLine(ObterPerguntaAleatoria());
		Console.WriteLine();

		Console.Write("Você pode começar em: ");
		ExibirContagemRegressiva(4);
		Console.Clear();

		List<string> respostas = ObterListaDoUsuario();
		_contador = respostas.Count;
		Console.WriteLine($"Você listou {_contador} item(ns).");

		ExibirMensagemFinal();
	}

	public string ObterPerguntaAleatoria()
	{
		int indice = _aleatorio.Next(_perguntas.Count);
		return _perguntas[indice];
	}

	public List<string> ObterListaDoUsuario()
	{
		List<string> respostas = new List<string>();
		DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());

		while (DateTime.Now < fim)
		{
			Console.Write("Digite um item: ");
			string resposta = Console.ReadLine() ?? string.Empty;

			if (!string.IsNullOrWhiteSpace(resposta))
			{
				respostas.Add(resposta.Trim());
			}
		}

		return respostas;
	}
}
