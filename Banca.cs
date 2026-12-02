namespace Jogo21;

internal class Banca : Jogador
{
    public bool DevePedirCarta(int pontosJogador)
    {
        // Se empatar a banca já vence.
        return CalcularPontos() < pontosJogador;
    }
}
