public abstract class Atividade
{
    private string _data;
    private int _duracao;

    public Atividade(string data, int duracao)
    {
        _data = data;
        _duracao = duracao;
    }

    public abstract double GetDistancia();

    public abstract double GetVelocidade();
    
    public double GetDuracao()
    {
        return _duracao;
    }

    public abstract double GetRitmo();

    public string GetResumo()
    {
        return $"{_data} {GetType().Name} ({_duracao} min) - Distância {GetDistancia():F1} km, Velocidade {GetVelocidade():F1} km/h, Ritmo: {GetRitmo():F1} min por km";
    }
}
