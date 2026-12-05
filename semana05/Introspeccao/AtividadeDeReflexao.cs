public class AtividadeDeReflexao : Atividade
{
	private List<string> _reflexoes;
	private List<string> _perguntas;
	private Random _aleatorio = new Random();

	public AtividadeDeReflexao(string nome, string descricao) : base(nome, descricao)
	{
		_reflexoes = new List<string>
		{
			"Pense em uma ocasião em que você defendeu outra pessoa.",
			"Pense em uma ocasião em que você fez algo realmente difícil.",
			"Pense em uma ocasião em que você ajudou alguém necessitado.",
			"Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
		};

		_perguntas = new List<string>
		{
			"Por que essa experiência foi significativa para você?",
			"Você já fez algo assim antes?",
			"Como você começou?",
			"Como você se sentiu quando terminou?",
			"O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
			"Qual é a sua coisa favorita sobre essa experiência?",
			"O que você pode aprender com essa experiência que se aplica a outras situações?",
			"O que você aprendeu sobre si mesmo por meio dessa experiência?",
			"Como você pode manter essa experiência em mente no futuro?"
		};
	}

	public void Executar()
	{
		ExibirMensagemInicial();

		DateTime inicio = DateTime.Now;
		DateTime fim = inicio.AddSeconds(ObterDuracao());

		Console.WriteLine("Reflita sobre a seguinte frase:");
		ExibirReflexao();
		Console.WriteLine();
		Console.WriteLine("Quando tiver algo em mente, pressione enter para continuar.");

		Console.ReadLine();

		Console.WriteLine("Agora reflita sobre cada uma das perguntas a seguir sobre essa experiência.");
		Console.Write("Você pode começar em: ");
		ExibirContagemRegressiva(4);
		Console.Clear();

		while (DateTime.Now < fim)
		{
			ExibirPerguntas();
		}

		ExibirMensagemFinal();
	}

	public string ObterReflexaoAleatoria()
	{
		return _reflexoes[_aleatorio.Next(_reflexoes.Count)];
	}

	public string ObterPerguntaAleatoria()
	{
		return _perguntas[_aleatorio.Next(_perguntas.Count)];
	}

	public void ExibirReflexao()
	{
		Console.WriteLine(ObterReflexaoAleatoria());
	}

	public void ExibirPerguntas()
	{
		Console.WriteLine(ObterPerguntaAleatoria());
		ExibirProgresso(5);
	}
}
