using System;

class Program
{
    static void Main(string[] args)
    {
        TarefaDeMatematica tarefaDeMatematica = new TarefaDeMatematica("7.3", "Problemas 8-19", "Jonatha", "Frações");
        Console.WriteLine(tarefaDeMatematica.ObterListaDeTarefas());
        
        TarefaDeRedacao tarefaDeRedacao = new TarefaDeRedacao("As Causas da Segunda Guerra Mundial", "Maria Antunes", "História da Europa");
        Console.WriteLine(tarefaDeRedacao.ObterInformacoesDaRedacao());
    }
}