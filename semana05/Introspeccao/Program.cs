using System;

class Program
{
    static void Main(string[] args)
    {
        int respostaMenu = 0;

        do
        {
            Console.WriteLine("Menu de opções:");
            Console.WriteLine("1. Iniciar a atividade de respiração");
            Console.WriteLine("2. Iniciar a atividade de reflexão");
            Console.WriteLine("3. Iniciar a atividade de listar");
            Console.WriteLine("4. Sair");
            Console.Write("Escolha uma das opções do menu: ");
            string opcao = Console.ReadLine();
            int.TryParse(opcao, out respostaMenu);

            Console.Clear();

            if (respostaMenu == 1)
            {
                AtividadeDeRespiracao atividadeDeRespiracao = new AtividadeDeRespiracao(
                    "Atividade 'Respiração'",
                    "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Esvazie sua mente e foque na sua respiração.");

                atividadeDeRespiracao.Executar();
            }
            else if (respostaMenu == 2)
            {
                AtividadeDeReflexao atividadeDeReflexao = new AtividadeDeReflexao("Atividade 'Reflexão'", "Esta atividade vai ajudar você a refletir sobre momentos da sua vida em que demonstrou força e resiliência. Isso vai ajudar você a reconhecer o poder que possui e como usá-lo em outro aspectos da sua vida.");

                atividadeDeReflexao.Executar();
            }
            else if (respostaMenu == 3)
            {
                AtividadeDeListagem atividadeDeListagem = new AtividadeDeListagem("Atividade 'Listagem'", "Esta atividade vai ajudar você a refletir sobre coisas boas da sua vida, pedindo que você liste o máximo de coisas que puder em determinada área.");

                atividadeDeListagem.Executar();
            }
            else if (respostaMenu != 4)
            {
                Console.WriteLine("Opção incorreta! Digite uma opção válida.");
            }
        }
        while (respostaMenu != 4);
    }
}
