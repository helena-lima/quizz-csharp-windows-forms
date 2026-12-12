using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quizz
{
    public partial class FrmConfiguracao : Form
    {
        public FrmConfiguracao()
        {
            InitializeComponent();
        }

        private void lblNome_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnComecar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            if (nome == "") //verifica se o nome está vazio, se sim, msg de aviso
            {
                MessageBox.Show("Introduz o nome do Jogador!");
                    txtNome.Focus();
                return;
                           
            }

            string tema = "";//propriedade 'checked' para verificar qual rdbutton está selecionado
            if (rdbDesporto.Checked == true)
            {
                tema = "Desporto";
            }
            else if (rdbHistoria.Checked == true)
            {
                tema = "História";
            }
            else if (rdbCinema.Checked == true)
            {
                tema = "Cinema";
            }
            else if (rdbMix.Checked == true)
            {
                tema = "Mix";
            }

            FrmJogo jogo = new FrmJogo(nome, tema);//cria o formulário e transmite os dados
            jogo.ShowDialog();//abre o formulario jogo
        }
    }
}
