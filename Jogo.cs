namespace Jogo21;

internal class Jogo
{
    private Baralho baralho = new Baralho();

    public Jogador Jogador { get; } = new Jogador();
    public Banca Banca { get; } = new Banca();
    public string Resultado { get; private set; } = "";
    public bool EmAndamento => Resultado == "";

    public Jogo()
    {
        DistribuirCartas();
    }

    public void PedirCarta()
    {
        if (!EmAndamento)
        {
            return;
        }

        Jogador.Receber(baralho.Comprar());

        if (Jogador.CalcularPontos() > 21)
        {
            Resultado = "Você passou de 21. A banca venceu.";
        }
    }

    public void Parar()
    {
        if (!EmAndamento)
        {
            return;
        }

        int pontosJogador = Jogador.CalcularPontos();

        while (Banca.DevePedirCarta(pontosJogador))
        {
            Banca.Receber(baralho.Comprar());
        }

        int pontosBanca = Banca.CalcularPontos();

        if (pontosBanca > 21)
        {
            Resultado = "A banca passou de 21. Você venceu!";
        }
        else if (pontosBanca == pontosJogador)
        {
            Resultado = "Empate. A banca venceu.";
        }
        else
        {
            Resultado = "A banca fez mais pontos e venceu.";
        }
    }

    public void Reiniciar()
    {
        baralho = new Baralho();
        Jogador.LimparMao();
        Banca.LimparMao();
        Resultado = "";
        DistribuirCartas();
    }

    private void DistribuirCartas()
    {
        for (int i = 0; i < 2; i++)
        {
            Jogador.Receber(baralho.Comprar());
            Banca.Receber(baralho.Comprar());
        }
    }
}
