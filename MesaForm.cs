namespace Jogo21;

internal class MesaForm : Form
{
    private readonly Jogo jogo = new Jogo();

    private readonly Label lblBanca = new Label();
    private readonly Label lblJogador = new Label();
    private readonly Label lblResultado = new Label();
    private readonly Button btnPedir = new Button();
    private readonly Button btnParar = new Button();
    private readonly Button btnReiniciar = new Button();

    public MesaForm()
    {
        Text = "Jogo de 21";
        ClientSize = new Size(540, 265);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 11);

        lblBanca.SetBounds(20, 20, 500, 55);
        lblJogador.SetBounds(20, 83, 500, 55);
        lblResultado.SetBounds(20, 153, 500, 40);

        btnPedir.Text = "Pedir Carta";
        btnPedir.SetBounds(20, 205, 145, 38);
        btnParar.Text = "Parar";
        btnParar.SetBounds(178, 205, 145, 38);
        btnReiniciar.Text = "Reiniciar Jogo";
        btnReiniciar.SetBounds(336, 205, 155, 38);

        Controls.AddRange(new Control[]
        {
            lblBanca, lblJogador, lblResultado, btnPedir, btnParar, btnReiniciar
        });

        btnPedir.Click += PedirCarta;
        btnParar.Click += Parar;
        btnReiniciar.Click += Reiniciar;

        AtualizarTela();
    }

    private void PedirCarta(object? sender, EventArgs e)
    {
        jogo.PedirCarta();
        AtualizarTela();
    }

    private void Parar(object? sender, EventArgs e)
    {
        jogo.Parar();
        AtualizarTela();
    }

    private void Reiniciar(object? sender, EventArgs e)
    {
        jogo.Reiniciar();
        AtualizarTela();
    }

    private void AtualizarTela()
    {
        lblJogador.Text = "Suas cartas: " + MostrarCartas(jogo.Jogador)
            + "\nPontos: " + jogo.Jogador.CalcularPontos();

        if (jogo.EmAndamento)
        {
            Carta primeiraCarta = jogo.Banca.Cartas[0];
            lblBanca.Text = "Banca: " + primeiraCarta.Nome + primeiraCarta.Naipe + "  [oculta]";
            lblResultado.Text = "Sua vez. Peça uma carta ou pare.";
        }
        else
        {
            lblBanca.Text = "Banca: " + MostrarCartas(jogo.Banca)
                + "\nPontos: " + jogo.Banca.CalcularPontos();
            lblResultado.Text = jogo.Resultado;
        }

        btnPedir.Enabled = jogo.EmAndamento;
        btnParar.Enabled = jogo.EmAndamento;
    }

    private string MostrarCartas(Jogador jogador)
    {
        string texto = "";
        foreach (Carta carta in jogador.Cartas)
        {
            texto += carta.Nome + carta.Naipe + "  ";
        }

        return texto;
    }
}
