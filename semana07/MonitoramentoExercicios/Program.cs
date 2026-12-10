using System;

class Program
{
    static void Main(string[] args)
    {
        List<Atividade> atividades = new List<Atividade>
        {
            new Corrida("03 Nov 2022", 30, 3.0),
            new Ciclismo("04 Nov 2022", 60, 20.0),
            new Natacao("05 Nov 2022", 45, 40)
        };

        foreach (Atividade atividade in atividades)
        {
            Console.WriteLine(atividade.GetResumo());
        }
    }
}