namespace Jogo21;

internal class Baralho
{
    private readonly List<Carta> cartas = new List<Carta>();

    public Baralho()
    {
        string[] nomes = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
        int[] valores = { 11, 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 10, 10 };
        string[] naipes = { "♠", "♥", "♣", "♦" };

        foreach (string naipe in naipes)
        {
            for (int i = 0; i < nomes.Length; i++)
            {
                cartas.Add(new Carta(nomes[i], naipe, valores[i]));
            }
        }
    }

    public Carta Comprar()
    {
        if (cartas.Count == 0)
        {
            throw new InvalidOperationException("O baralho está vazio.");
        }

        int posicao = Random.Shared.Next(cartas.Count);
        Carta carta = cartas[posicao];
        cartas.RemoveAt(posicao);
        return carta;
    }
}
