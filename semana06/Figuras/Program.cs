class Program
{
    static void Main()
    {
        List<Figura> figuras = new List<Figura>
        {
            new Quadrado("Vermelho", 5),
            new Retangulo("Azul", 4, 6),
            new Circulo("Verde", 3)
        };

        foreach (Figura figura in figuras)
        {
            Console.WriteLine($"Cor: {figura.ObterCor()} | Área: {figura.ObterArea():F2}");
        }
    }
}
