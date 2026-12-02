namespace Jogo21;

internal class Jogador
{
    private readonly List<Carta> cartas = new List<Carta>();
    public IReadOnlyList<Carta> Cartas { get; }

    public Jogador()
    {
        Cartas = cartas.AsReadOnly();
    }

    public void Receber(Carta carta)
    {
        cartas.Add(carta);
    }

    public void LimparMao()
    {
        cartas.Clear();
    }

    public int CalcularPontos()
    {
        int total = 0;
        int ases = 0;

        foreach (Carta carta in cartas)
        {
            total += carta.Valor;
            if (carta.Nome == "A")
            {
                ases++;
            }
        }

        // Subtrair 10 pra um Ás passar de 11 para 1 ponto.
        while (total > 21 && ases > 0)
        {
            total -= 10;
            ases--;
        }

        return total;
    }
}
