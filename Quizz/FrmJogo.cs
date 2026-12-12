using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Media;

namespace Quizz
{
    public partial class FrmJogo : Form
    {
        //variáveis que vão armazenar as infos durante td a partida
        //p/serem utilizadas dps p/ guardar os highscores
        string nomeJogador;
        string temaEscolhido;
        XmlDocument doc = new XmlDocument();
        XmlNodeList perguntas;
        int nivelAtual = 1;
        int numeroPergunta = 1;
        int certasNivel = 0; //será usada p/ determinar se pode passar de nível
        int totalCertas = 0; //será usada nos highscores
        int tempo = 0;
        List<XmlNode> perguntasFiltradas = new List<XmlNode>();
        Random sorteio = new Random();
        XmlNode perguntaAtual; //vai armazenar a perg da vez p/ q nao volte a ser sorteada
        XmlNodeList respostas;// armazena as opções de resp da perg atual
        int respostaCorreta; //guarda o índice da opç correta


        public FrmJogo()//método construtor do formulário
        {
            InitializeComponent();

        }
        public FrmJogo(string nome, string tema)//2º construtor q recebe 2 parametros do tipo string
        {
            InitializeComponent();

            nomeJogador = nome;
            temaEscolhido = tema;
            lblJogador.Text = $"Jogador: {nomeJogador}";
            lblTema.Text = $"Tema: {temaEscolhido}";
            CarregarPerguntas(); //chama o método 'CarregarPerguntas' e carrega o fich XML
                                 //qnd iniciar nv partida
            FiltrarPerguntas();
            MostrarPergunta();

        }

        private void CarregarPerguntas()
        {
            doc.Load("Perguntas.xml");//carrega o conteúdo do fich xml p/ a variáv doc
            perguntas = doc.GetElementsByTagName("Pergunta");//find elements XML com o nome
                                                             //'Pergunta' e armazena na variável'perguntas'
            
        }

        private void FiltrarPerguntas()
        {
            perguntasFiltradas.Clear(); //qnd o jogador mudar de nvl é eliminado os elmts q estavam na lista

            foreach (XmlNode pergunta in perguntas) //percorre todas as perguntas carregadas
            {
                string tema = pergunta.Attributes["tema"].Value;//obtém o valor do atrib 'tema'
                int nivel = int.Parse(pergunta.Attributes["nivel"].Value);//obtém o valor do atrib 'nível'

                if (nivel == nivelAtual &&
                    (tema == temaEscolhido || temaEscolhido == "Mix"))
                {
                    perguntasFiltradas.Add(pergunta); //método 'Add()' add a perg à lista de perg filtradas
                }
            }
            
        }

        //Método q vai sortear 1 pergunta;Guardar a pergunta sorteada;
        //Retirar a pergunta da lista;Apresentar o enunciado;
        //Obter as 4 respostas;Preencher os 4 rdbuttons
        //Limpar as seleções
        private void MostrarPergunta() 
        {
            if (perguntasFiltradas.Count == 0)
            {
                tmrJogo.Stop();
                MessageBox.Show("Não existem mais perguntas disponíveis!");
                btnConfirmar.Enabled = false;
                return;
            }
            int indice = sorteio.Next(perguntasFiltradas.Count);
            perguntaAtual = perguntasFiltradas[indice];//obtém a pergunta q está na posição sorteada e
                                                       //guarda-a na variável 'perguntaAtual'
            perguntasFiltradas.RemoveAt(indice);// remove o elemento q está na posição indicada - perg repetidas
            lblPergunta.Text = perguntaAtual["Texto"].InnerText;
            respostas = perguntaAtual.SelectNodes("Resposta");// Obtém as respostas da pergunta atual
                                                              // Apresenta as quatro opções de resposta
            rdbResposta1.Text = respostas[0].InnerText;
            rdbResposta2.Text = respostas[1].InnerText;
            rdbResposta3.Text = respostas[2].InnerText;
            rdbResposta4.Text = respostas[3].InnerText;

            // Limpa a seleção das respostas anteriores
            rdbResposta1.Checked = false;
            rdbResposta2.Checked = false;
            rdbResposta3.Checked = false;
            rdbResposta4.Checked = false;

            // Identifica a posição da resposta correta
            for (int i = 0; i < respostas.Count; i++)
            {
                if (respostas[i].Attributes["correta"].Value == "true")
                {
                    respostaCorreta = i;
                }
            }

        }

        private void TerminarNivel()
        {
            // Verifica se o jogador não conseguiu passar de nível
            if (certasNivel < 4)
            {
                tmrJogo.Stop();
                GuardarHighscore();
                btnConfirmar.Enabled = false;

                SoundPlayer somDerrota = new SoundPlayer(Properties.Resources.GameOver);
                somDerrota.Play();

                MessageBox.Show(
                    $"Fim de jogo!\nTotal de respostas certas: {totalCertas}",
                    "Game Over",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);

                this.Close();
                return;
            }

            // Verifica se o jogador concluiu o último nível
            if (nivelAtual == 3)
            {
                tmrJogo.Stop();
                GuardarHighscore();
                btnConfirmar.Enabled = false;

                SoundPlayer somVitoria = new SoundPlayer(Properties.Resources.Vitoria);
                somVitoria.Play();

                MessageBox.Show(
                    $"Parabéns! Concluíste o jogo!\nTotal de respostas certas: {totalCertas}",
                    "Vitória",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.None);

                this.Close();
                return;
            }

            // Reproduz o som de avanço de nível
            SoundPlayer somNivel = new SoundPlayer(Properties.Resources.ProximoNivel);
            somNivel.Play();

            MessageBox.Show(
                $"Parabéns! Concluíste o nível {nivelAtual} com {certasNivel} respostas certas!\n\nAvançaste para o nível {nivelAtual + 1}.",
                "Nível concluído",
                MessageBoxButtons.OK,
                MessageBoxIcon.None);

            // Avança para o próximo nível
            nivelAtual++;
            numeroPergunta = 1;
            certasNivel = 0;

            lblNivel.Text = $"{nivelAtual} / 3";
            lblNumeroPergunta.Text = $"{numeroPergunta} / 5";

            FiltrarPerguntas();
            MostrarPergunta();
        }

        private void GuardarHighscore()
        {
            XmlDocument docHighscores = new XmlDocument();
            docHighscores.Load("Highscores.xml");
            XmlElement jogador = docHighscores.CreateElement("Jogador");
            jogador.SetAttribute("nome", nomeJogador);
            jogador.SetAttribute("tema", temaEscolhido);
            jogador.SetAttribute("certas", totalCertas.ToString());
            jogador.SetAttribute("tempo", tempo.ToString());
            docHighscores.DocumentElement.AppendChild(jogador); //
            docHighscores.Save("Highscores.xml"); //
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            int respostaJogador = -1;
            if (rdbResposta1.Checked == true)
            {
                respostaJogador = 0;
            }
            else if (rdbResposta2.Checked == true)
            {
                respostaJogador = 1;
            }
            else if (rdbResposta3.Checked == true)
            {
                respostaJogador = 2;
            }
            else if (rdbResposta4.Checked == true)
            {
                respostaJogador = 3;
            }
            if (respostaJogador == -1)
            {
                MessageBox.Show("Seleciona uma resposta!");
                return;
            }
            if (respostaJogador == respostaCorreta)
            {
                certasNivel++;
                totalCertas++;
                MessageBox.Show("Resposta correta!");
            }
            else
            {
                MessageBox.Show("Resposta incorreta!");
            }

            lblCertas.Text = $"Respostas certas: {totalCertas}";

            if (numeroPergunta < 5)
            {
                numeroPergunta++;

                // Atualiza o contador de perguntas
                lblNumeroPergunta.Text = $"{numeroPergunta} / 5";

                // Apresenta uma nova pergunta
                MostrarPergunta();
            }
            else
            {
                TerminarNivel(); 
            }

        }

        private void FrmJogo_Load(object sender, EventArgs e)
        {
            btnConfirmar.Focus();

            rdbResposta1.Checked = false;
            rdbResposta2.Checked = false;
            rdbResposta3.Checked = false;
            rdbResposta4.Checked = false;
            tmrJogo.Start();
        }

        private void tmrJogo_Tick(object sender, EventArgs e)
        {
            tempo++;//acrescenta 1s

            int minutos = tempo / 60;//calcula os minutos completos
            int segundos = tempo % 60;//calcula os segundos restantes

            lblTempo.Text = $"{minutos:00}:{segundos:00}";
        }

        private void btnDesistir_Click(object sender, EventArgs e)
        {
            DialogResult escolha = MessageBox.Show( //guarda a opção selecionada pelo jogador
    "Tens a certeza que pretendes desistir?",
    "Desistir do jogo",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (escolha == DialogResult.Yes)
            {
                tmrJogo.Stop();
                this.Close(); //fecha o formulário atual
            }
        }
    }
}
