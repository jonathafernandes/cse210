public class AtividadeDeRespiracao : Atividade
{
    public AtividadeDeRespiracao(string nome, string descricao) : base(nome, descricao)
    { }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime inicio = DateTime.Now;
        DateTime fim = inicio.AddSeconds(ObterDuracao());

        while (DateTime.Now < fim)
        {
            int segundosRestantes = (int)(fim - DateTime.Now).TotalSeconds;

            if (segundosRestantes <= 0)
            {
                break;
            }

            Console.WriteLine("Inspire...");
            ExibirContagemRegressiva(
                Math.Min(4, segundosRestantes)
            );

            segundosRestantes =
                (int)(fim - DateTime.Now).TotalSeconds;

            if (segundosRestantes <= 0)
            {
                break;
            }

            Console.WriteLine("Expire...");
            ExibirContagemRegressiva(
                Math.Min(4, segundosRestantes)
            );
        }

        ExibirMensagemFinal();
    }
}