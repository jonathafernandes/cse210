public class Corrida : Atividade
{
    private double _distancia;

    public Corrida(string data, int duracao, double distancia)
        : base(data, duracao)
    {
        _distancia = distancia;
    }

    public override double GetDistancia()
    {
        return _distancia;
    }

    public override double GetVelocidade()
    {
        return GetDistancia() / GetDuracao() * 60;
    }

    public override double GetRitmo()
    {
        return GetDuracao() / GetDistancia();
    }
}
