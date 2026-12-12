namespace Quizz
{
    partial class FrmHighscores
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblPosicao = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblTema = new System.Windows.Forms.Label();
            this.lblCertas = new System.Windows.Forms.Label();
            this.lblTempo = new System.Windows.Forms.Label();
            this.lstHighscores = new System.Windows.Forms.ListBox();
            this.lblCriterio = new System.Windows.Forms.Label();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.lblRodape = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 32.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(255)))), ((int)(((byte)(57)))));
            this.lblTitulo.Location = new System.Drawing.Point(42, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(700, 65);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "HIGHSCORES";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(139)))), ((int)(((byte)(250)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(42, 80);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(700, 35);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Os melhores jogadores";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPosicao
            // 
            this.lblPosicao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(26)))), ((int)(((byte)(48)))));
            this.lblPosicao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPosicao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.lblPosicao.Location = new System.Drawing.Point(42, 135);
            this.lblPosicao.Name = "lblPosicao";
            this.lblPosicao.Size = new System.Drawing.Size(78, 40);
            this.lblPosicao.TabIndex = 2;
            this.lblPosicao.Text = "POS.";
            this.lblPosicao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNome
            // 
            this.lblNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(26)))), ((int)(((byte)(48)))));
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.lblNome.Location = new System.Drawing.Point(120, 135);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(210, 40);
            this.lblNome.TabIndex = 3;
            this.lblNome.Text = "JOGADOR";
            this.lblNome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTema
            // 
            this.lblTema.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(26)))), ((int)(((byte)(48)))));
            this.lblTema.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.lblTema.Location = new System.Drawing.Point(330, 135);
            this.lblTema.Name = "lblTema";
            this.lblTema.Size = new System.Drawing.Size(165, 40);
            this.lblTema.TabIndex = 4;
            this.lblTema.Text = "TEMA";
            this.lblTema.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCertas
            // 
            this.lblCertas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(26)))), ((int)(((byte)(48)))));
            this.lblCertas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCertas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.lblCertas.Location = new System.Drawing.Point(495, 135);
            this.lblCertas.Name = "lblCertas";
            this.lblCertas.Size = new System.Drawing.Size(125, 40);
            this.lblCertas.TabIndex = 5;
            this.lblCertas.Text = "CERTAS";
            this.lblCertas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTempo
            // 
            this.lblTempo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(26)))), ((int)(((byte)(48)))));
            this.lblTempo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTempo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.lblTempo.Location = new System.Drawing.Point(620, 135);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(122, 40);
            this.lblTempo.TabIndex = 6;
            this.lblTempo.Text = "TEMPO";
            this.lblTempo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lstHighscores
            // 
            this.lstHighscores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lstHighscores.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstHighscores.Font = new System.Drawing.Font("Consolas", 11F);
            this.lstHighscores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.lstHighscores.FormattingEnabled = true;
            this.lstHighscores.HorizontalScrollbar = true;
            this.lstHighscores.IntegralHeight = false;
            this.lstHighscores.ItemHeight = 18;
            this.lstHighscores.Location = new System.Drawing.Point(42, 180);
            this.lstHighscores.Name = "lstHighscores";
            this.lstHighscores.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstHighscores.Size = new System.Drawing.Size(700, 240);
            this.lstHighscores.TabIndex = 7;
            // 
            // lblCriterio
            // 
            this.lblCriterio.BackColor = System.Drawing.Color.Transparent;
            this.lblCriterio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(161)))), ((int)(((byte)(170)))));
            this.lblCriterio.Location = new System.Drawing.Point(42, 425);
            this.lblCriterio.Name = "lblCriterio";
            this.lblCriterio.Size = new System.Drawing.Size(700, 30);
            this.lblCriterio.TabIndex = 8;
            this.lblCriterio.Text = "Classificação por respostas certas e menor tempo.";
            this.lblCriterio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(26)))), ((int)(((byte)(48)))));
            this.btnVoltar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVoltar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(92)))), ((int)(((byte)(246)))));
            this.btnVoltar.FlatAppearance.BorderSize = 2;
            this.btnVoltar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(45)))), ((int)(((byte)(110)))));
            this.btnVoltar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(35)))), ((int)(((byte)(85)))));
            this.btnVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnVoltar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.btnVoltar.Location = new System.Drawing.Point(262, 465);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(260, 48);
            this.btnVoltar.TabIndex = 9;
            this.btnVoltar.Text = "VOLTAR AO MENU";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // lblRodape
            // 
            this.lblRodape.BackColor = System.Drawing.Color.Transparent;
            this.lblRodape.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRodape.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(113)))), ((int)(((byte)(122)))));
            this.lblRodape.Location = new System.Drawing.Point(92, 530);
            this.lblRodape.Name = "lblRodape";
            this.lblRodape.Size = new System.Drawing.Size(600, 25);
            this.lblRodape.TabIndex = 10;
            this.lblRodape.Text = "UC00607 | CINEL | 2026 | Helena Lima";
            this.lblRodape.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmHighscores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(915, 734);
            this.Controls.Add(this.lblRodape);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.lblCriterio);
            this.Controls.Add(this.lstHighscores);
            this.Controls.Add(this.lblTempo);
            this.Controls.Add(this.lblCertas);
            this.Controls.Add(this.lblTema);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblPosicao);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FrmHighscores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz - Highscores";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblPosicao;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblTema;
        private System.Windows.Forms.Label lblCertas;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.ListBox lstHighscores;
        private System.Windows.Forms.Label lblCriterio;
        private System.Windows.Forms.Button btnVoltar;
        private System.Windows.Forms.Label lblRodape;
    }
}