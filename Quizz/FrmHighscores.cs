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

namespace Quizz
{
    public partial class FrmHighscores : Form
    {

        public FrmHighscores()
        {
            InitializeComponent();
            CarregarHighscores();
        }

        private void CarregarHighscores()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load("Highscores.xml");

            XmlNodeList jogadores = doc.GetElementsByTagName("Jogador");

            List<XmlNode> listaJogadores = new List<XmlNode>();

            foreach (XmlNode jogador in jogadores)
            {
                listaJogadores.Add(jogador);
            }

            for (int i = 0; i < listaJogadores.Count - 1; i++)
            {
                for (int j = i + 1; j < listaJogadores.Count; j++)
                {
                    int certas1 = int.Parse(listaJogadores[i].Attributes["certas"].Value);
                    int certas2 = int.Parse(listaJogadores[j].Attributes["certas"].Value);

                    int tempo1 = int.Parse(listaJogadores[i].Attributes["tempo"].Value);
                    int tempo2 = int.Parse(listaJogadores[j].Attributes["tempo"].Value);

                    if (certas2 > certas1 ||
                       (certas2 == certas1 && tempo2 < tempo1))
                    {
                        XmlNode auxiliar = listaJogadores[i];

                        listaJogadores[i] = listaJogadores[j];
                        listaJogadores[j] = auxiliar;
                    }
                }
            }
            lstHighscores.Items.Clear();

            int posicao = 1;

            foreach (XmlNode jogador in listaJogadores)
            {
                string nome = jogador.Attributes["nome"].Value;
                string tema = jogador.Attributes["tema"].Value;
                int certas = int.Parse(jogador.Attributes["certas"].Value);
                int tempo = int.Parse(jogador.Attributes["tempo"].Value);

                int minutos = tempo / 60;
                int segundos = tempo % 60;

                string tempoFormatado = $"{minutos:00}:{segundos:00}";

                lstHighscores.Items.Add($"{posicao,-10}{nome,-26}{tema,-21}{certas,-16}{tempoFormatado}");

                posicao++;
            }

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
