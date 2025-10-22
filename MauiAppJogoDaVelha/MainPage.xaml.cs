namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        int jogadas = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (!string.IsNullOrEmpty(btn.Text))
            {
                return;
            }

            btn.IsEnabled = false;

            btn.Text = vez;
            jogadas++;

            if (verificarVitoria())
            {
                DisplayAlert("Fim de jogo", $"Parabéns! O jogador '{btn.Text}' ganhou!", "Novo Jogo");
                Zerar();
            }
            else if (jogadas == 9)
            {
                DisplayAlert("fim de jogo", "Deu Velha", "Novo Jogo");
                Zerar();
            }
            else 
            {
                vez = (vez == "X") ? "O" : "X";
            }
           

        }//fecha método

        private bool verificarVitoria()
        {
            Button[] botoes = new Button[] { btn10, btn11, btn12,
                                             btn20, btn21, btn22,
                                             btn30, btn31, btn32 };

            var combinacoesVencedoras = new (int, int, int)[]
                {
                    (0,1,2),
                    (3,4,5),
                    (6,7,8),

                    (0,3,6),
                    (1,4,7),
                    (2,5,8),

                    (0,4,8),
                    (2,4,6)
                };

            foreach (var comb in combinacoesVencedoras)
            {
                string t1 = botoes[comb.Item1].Text;
                string t2 = botoes[comb.Item2].Text;
                string t3 = botoes[comb.Item3].Text;

                if (!string.IsNullOrEmpty(t1) && t1 == t2 && t2 == t3)
                {
                    return true;
                }
            }

            return false;
        }

        void Zerar()
        {
            var parentGrid = btn10.Parent as Grid;

            if (parentGrid != null)
            {
                foreach (var child in parentGrid.Children)
                {
                    if (child is Button button)
                    {
                        button.Text = string.Empty;
                        button.IsEnabled = true;
                    }
                }
            }

            vez = "X";
            jogadas = 0;
        }

    }//fecha classe

}
