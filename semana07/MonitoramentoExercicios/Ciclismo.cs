public class Ciclismo : Atividade
{
    private double _velocidade;

    public Ciclismo(string data, int duracao, double velocidade)
        : base(data, duracao)
    {
        _velocidade = velocidade;
    }

    public override double GetDistancia()
    {
        return _velocidade * GetDuracao() / 60;
    }

    public override double GetVelocidade()
    {
        return _velocidade;
    }

    public override double GetRitmo()
    {
        return 60 / GetVelocidade();
    }
}
