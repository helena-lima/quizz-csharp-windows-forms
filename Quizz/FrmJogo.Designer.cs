namespace Quizz
{
    partial class FrmJogo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblJogador = new System.Windows.Forms.Label();
            this.lblTema = new System.Windows.Forms.Label();
            this.lblTituloNivel = new System.Windows.Forms.Label();
            this.lblTituloPergunta = new System.Windows.Forms.Label();
            this.lblTituloTempo = new System.Windows.Forms.Label();
            this.lblNivel = new System.Windows.Forms.Label();
            this.lblNumeroPergunta = new System.Windows.Forms.Label();
            this.lblTempo = new System.Windows.Forms.Label();
            this.lblPergunta = new System.Windows.Forms.Label();
            this.rdbResposta1 = new System.Windows.Forms.RadioButton();
            this.rdbResposta2 = new System.Windows.Forms.RadioButton();
            this.rdbResposta3 = new System.Windows.Forms.RadioButton();
            this.rdbResposta4 = new System.Windows.Forms.RadioButton();
            this.lblCertas = new System.Windows.Forms.Label();
            this.btnDesistir = new System.Windows.Forms.Button();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.lblRodape = new System.Windows.Forms.Label();
            this.tmrJogo = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblJogador
            // 
            this.lblJogador.BackColor = System.Drawing.Color.Transparent;
            this.lblJogador.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblJogador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.lblJogador.Location = new System.Drawing.Point(30, 10);
            this.lblJogador.Name = "lblJogador";
            this.lblJogador.Size = new System.Drawing.Size(350, 35);
            this.lblJogador.TabIndex = 0;
            this.lblJogador.Text = "Jogador:";
            this.lblJogador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTema
            // 
            this.lblTema.BackColor = System.Drawing.Color.Transparent;
            this.lblTema.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.lblTema.Location = new System.Drawing.Point(404, 10);
            this.lblTema.Name = "lblTema";
            this.lblTema.Size = new System.Drawing.Size(350, 35);
            this.lblTema.TabIndex = 1;
            this.lblTema.Text = "Tema:";
            this.lblTema.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTituloNivel
            // 
            this.lblTituloNivel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lblTituloNivel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloNivel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(161)))), ((int)(((byte)(170)))));
            this.lblTituloNivel.Location = new System.Drawing.Point(30, 55);
            this.lblTituloNivel.Name = "lblTituloNivel";
            this.lblTituloNivel.Size = new System.Drawing.Size(220, 28);
            this.lblTituloNivel.TabIndex = 2;
            this.lblTituloNivel.Text = "\tNÍVEL";
            this.lblTituloNivel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloPergunta
            // 
            this.lblTituloPergunta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lblTituloPergunta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloPergunta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(161)))), ((int)(((byte)(170)))));
            this.lblTituloPergunta.Location = new System.Drawing.Point(282, 55);
            this.lblTituloPergunta.Name = "lblTituloPergunta";
            this.lblTituloPergunta.Size = new System.Drawing.Size(220, 28);
            this.lblTituloPergunta.TabIndex = 3;
            this.lblTituloPergunta.Text = "PERGUNTA";
            this.lblTituloPergunta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloTempo
            // 
            this.lblTituloTempo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lblTituloTempo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloTempo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(161)))), ((int)(((byte)(170)))));
            this.lblTituloTempo.Location = new System.Drawing.Point(534, 55);
            this.lblTituloTempo.Name = "lblTituloTempo";
            this.lblTituloTempo.Size = new System.Drawing.Size(220, 28);
            this.lblTituloTempo.TabIndex = 4;
            this.lblTituloTempo.Text = "TEMPO";
            this.lblTituloTempo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNivel
            // 
            this.lblNivel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lblNivel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblNivel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(255)))), ((int)(((byte)(57)))));
            this.lblNivel.Location = new System.Drawing.Point(30, 83);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Size = new System.Drawing.Size(220, 42);
            this.lblNivel.TabIndex = 5;
            this.lblNivel.Text = "1 / 3";
            this.lblNivel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNumeroPergunta
            // 
            this.lblNumeroPergunta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lblNumeroPergunta.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblNumeroPergunta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(255)))), ((int)(((byte)(57)))));
            this.lblNumeroPergunta.Location = new System.Drawing.Point(282, 83);
            this.lblNumeroPergunta.Name = "lblNumeroPergunta";
            this.lblNumeroPergunta.Size = new System.Drawing.Size(220, 42);
            this.lblNumeroPergunta.TabIndex = 6;
            this.lblNumeroPergunta.Text = "1 / 5";
            this.lblNumeroPergunta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTempo
            // 
            this.lblTempo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lblTempo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTempo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(255)))), ((int)(((byte)(57)))));
            this.lblTempo.Location = new System.Drawing.Point(534, 83);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(220, 42);
            this.lblTempo.TabIndex = 7;
            this.lblTempo.Text = "00:00";
            this.lblTempo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPergunta
            // 
            this.lblPergunta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(26)))), ((int)(((byte)(48)))));
            this.lblPergunta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPergunta.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPergunta.ForeColor = System.Drawing.Color.White;
            this.lblPergunta.Location = new System.Drawing.Point(30, 145);
            this.lblPergunta.Name = "lblPergunta";
            this.lblPergunta.Padding = new System.Windows.Forms.Padding(15, 5, 15, 5);
            this.lblPergunta.Size = new System.Drawing.Size(724, 92);
            this.lblPergunta.TabIndex = 8;
            this.lblPergunta.Text = "Quantos jogadores tem uma equipa de futebol em campo?";
            this.lblPergunta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdbResposta1
            // 
            this.rdbResposta1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.rdbResposta1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbResposta1.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdbResposta1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.rdbResposta1.Location = new System.Drawing.Point(30, 255);
            this.rdbResposta1.Name = "rdbResposta1";
            this.rdbResposta1.Padding = new System.Windows.Forms.Padding(15, 0, 10, 0);
            this.rdbResposta1.Size = new System.Drawing.Size(724, 39);
            this.rdbResposta1.TabIndex = 9;
            this.rdbResposta1.Text = "9 jogadores";
            this.rdbResposta1.UseVisualStyleBackColor = false;
            // 
            // rdbResposta2
            // 
            this.rdbResposta2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.rdbResposta2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbResposta2.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdbResposta2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.rdbResposta2.Location = new System.Drawing.Point(30, 300);
            this.rdbResposta2.Name = "rdbResposta2";
            this.rdbResposta2.Padding = new System.Windows.Forms.Padding(15, 0, 10, 0);
            this.rdbResposta2.Size = new System.Drawing.Size(724, 39);
            this.rdbResposta2.TabIndex = 10;
            this.rdbResposta2.Text = "10 jogadores";
            this.rdbResposta2.UseVisualStyleBackColor = false;
            // 
            // rdbResposta3
            // 
            this.rdbResposta3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.rdbResposta3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbResposta3.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdbResposta3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.rdbResposta3.Location = new System.Drawing.Point(30, 345);
            this.rdbResposta3.Name = "rdbResposta3";
            this.rdbResposta3.Padding = new System.Windows.Forms.Padding(15, 0, 10, 0);
            this.rdbResposta3.Size = new System.Drawing.Size(724, 39);
            this.rdbResposta3.TabIndex = 11;
            this.rdbResposta3.Text = "11 jogadores";
            this.rdbResposta3.UseVisualStyleBackColor = false;
            // 
            // rdbResposta4
            // 
            this.rdbResposta4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.rdbResposta4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbResposta4.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdbResposta4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.rdbResposta4.Location = new System.Drawing.Point(30, 390);
            this.rdbResposta4.Name = "rdbResposta4";
            this.rdbResposta4.Padding = new System.Windows.Forms.Padding(15, 0, 10, 0);
            this.rdbResposta4.Size = new System.Drawing.Size(724, 39);
            this.rdbResposta4.TabIndex = 12;
            this.rdbResposta4.Text = "12 jogadores";
            this.rdbResposta4.UseVisualStyleBackColor = false;
            // 
            // lblCertas
            // 
            this.lblCertas.BackColor = System.Drawing.Color.Transparent;
            this.lblCertas.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCertas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(255)))), ((int)(((byte)(57)))));
            this.lblCertas.Location = new System.Drawing.Point(30, 435);
            this.lblCertas.Name = "lblCertas";
            this.lblCertas.Size = new System.Drawing.Size(400, 30);
            this.lblCertas.TabIndex = 13;
            this.lblCertas.Text = "Respostas certas: 0";
            this.lblCertas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDesistir
            // 
            this.btnDesistir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(26)))), ((int)(((byte)(48)))));
            this.btnDesistir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDesistir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(92)))), ((int)(((byte)(246)))));
            this.btnDesistir.FlatAppearance.BorderSize = 2;
            this.btnDesistir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(45)))), ((int)(((byte)(110)))));
            this.btnDesistir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(35)))), ((int)(((byte)(85)))));
            this.btnDesistir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDesistir.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDesistir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.btnDesistir.Location = new System.Drawing.Point(30, 475);
            this.btnDesistir.Name = "btnDesistir";
            this.btnDesistir.Size = new System.Drawing.Size(200, 48);
            this.btnDesistir.TabIndex = 14;
            this.btnDesistir.Text = "DESISTIR";
            this.btnDesistir.UseVisualStyleBackColor = false;
            this.btnDesistir.Click += new System.EventHandler(this.btnDesistir_Click);
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(255)))), ((int)(((byte)(57)))));
            this.btnConfirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmar.FlatAppearance.BorderSize = 0;
            this.btnConfirmar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(200)))), ((int)(((byte)(20)))));
            this.btnConfirmar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(230)))), ((int)(((byte)(35)))));
            this.btnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnConfirmar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(20)))));
            this.btnConfirmar.Location = new System.Drawing.Point(450, 475);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(304, 48);
            this.btnConfirmar.TabIndex = 15;
            this.btnConfirmar.Text = "CONFIRMAR RESPOSTA";
            this.btnConfirmar.UseVisualStyleBackColor = false;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // 
            // lblRodape
            // 
            this.lblRodape.BackColor = System.Drawing.Color.Transparent;
            this.lblRodape.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRodape.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(113)))), ((int)(((byte)(122)))));
            this.lblRodape.Location = new System.Drawing.Point(92, 530);
            this.lblRodape.Name = "lblRodape";
            this.lblRodape.Size = new System.Drawing.Size(600, 25);
            this.lblRodape.TabIndex = 16;
            this.lblRodape.Text = "\tUC00607 | CINEL | 2026 | Helena Lima";
            this.lblRodape.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRodape.UseMnemonic = false;
            // 
            // tmrJogo
            // 
            this.tmrJogo.Interval = 1000;
            this.tmrJogo.Tick += new System.EventHandler(this.tmrJogo_Tick);
            // 
            // FrmJogo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(915, 734);
            this.Controls.Add(this.lblRodape);
            this.Controls.Add(this.btnConfirmar);
            this.Controls.Add(this.btnDesistir);
            this.Controls.Add(this.lblCertas);
            this.Controls.Add(this.rdbResposta4);
            this.Controls.Add(this.rdbResposta3);
            this.Controls.Add(this.rdbResposta2);
            this.Controls.Add(this.rdbResposta1);
            this.Controls.Add(this.lblPergunta);
            this.Controls.Add(this.lblTempo);
            this.Controls.Add(this.lblNumeroPergunta);
            this.Controls.Add(this.lblNivel);
            this.Controls.Add(this.lblTituloTempo);
            this.Controls.Add(this.lblTituloPergunta);
            this.Controls.Add(this.lblTituloNivel);
            this.Controls.Add(this.lblTema);
            this.Controls.Add(this.lblJogador);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FrmJogo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz - Jogo da Sabedoria";
            this.Load += new System.EventHandler(this.FrmJogo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblJogador;
        private System.Windows.Forms.Label lblTema;
        private System.Windows.Forms.Label lblTituloNivel;
        private System.Windows.Forms.Label lblTituloPergunta;
        private System.Windows.Forms.Label lblTituloTempo;
        private System.Windows.Forms.Label lblNivel;
        private System.Windows.Forms.Label lblNumeroPergunta;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.Label lblPergunta;
        private System.Windows.Forms.RadioButton rdbResposta1;
        private System.Windows.Forms.RadioButton rdbResposta2;
        private System.Windows.Forms.RadioButton rdbResposta3;
        private System.Windows.Forms.RadioButton rdbResposta4;
        private System.Windows.Forms.Label lblCertas;
        private System.Windows.Forms.Button btnDesistir;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Label lblRodape;
        private System.Windows.Forms.Timer tmrJogo;
    }
}