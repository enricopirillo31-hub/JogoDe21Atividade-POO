namespace Jogo21;

internal class Carta
{
    public string Nome { get; }
    public string Naipe { get; }
    public int Valor { get; }

    public Carta(string nome, string naipe, int valor)
    {
        Nome = nome;
        Naipe = naipe;
        Valor = valor;
    }
}
