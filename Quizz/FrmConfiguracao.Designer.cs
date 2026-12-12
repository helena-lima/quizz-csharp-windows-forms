namespace Quizz
{
    partial class FrmConfiguracao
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
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.grpTemas = new System.Windows.Forms.GroupBox();
            this.rdbMix = new System.Windows.Forms.RadioButton();
            this.rdbCinema = new System.Windows.Forms.RadioButton();
            this.rdbHistoria = new System.Windows.Forms.RadioButton();
            this.rdbDesporto = new System.Windows.Forms.RadioButton();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.btnComecar = new System.Windows.Forms.Button();
            this.lblRodape = new System.Windows.Forms.Label();
            this.grpTemas.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(255)))), ((int)(((byte)(57)))));
            this.lblTitulo.Location = new System.Drawing.Point(114, 26);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(600, 60);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "NOVO JOGO";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(161)))), ((int)(((byte)(170)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(314, 86);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(600, 30);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Prepara-te para o desafio!";
            // 
            // lblNome
            // 
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.lblNome.Location = new System.Drawing.Point(142, 125);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(500, 30);
            this.lblNome.TabIndex = 2;
            this.lblNome.Text = "Nome do jogador";
            this.lblNome.Click += new System.EventHandler(this.lblNome_Click);
            // 
            // txtNome
            // 
            this.txtNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.txtNome.Location = new System.Drawing.Point(142, 158);
            this.txtNome.MaxLength = 30;
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(500, 32);
            this.txtNome.TabIndex = 0;
            // 
            // grpTemas
            // 
            this.grpTemas.Controls.Add(this.rdbMix);
            this.grpTemas.Controls.Add(this.rdbCinema);
            this.grpTemas.Controls.Add(this.rdbHistoria);
            this.grpTemas.Controls.Add(this.rdbDesporto);
            this.grpTemas.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.grpTemas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.grpTemas.Location = new System.Drawing.Point(142, 218);
            this.grpTemas.Name = "grpTemas";
            this.grpTemas.Size = new System.Drawing.Size(500, 200);
            this.grpTemas.TabIndex = 1;
            this.grpTemas.TabStop = false;
            this.grpTemas.Text = "\tEscolhe o tema";
            // 
            // rdbMix
            // 
            this.rdbMix.AutoSize = true;
            this.rdbMix.BackColor = System.Drawing.Color.Transparent;
            this.rdbMix.Checked = true;
            this.rdbMix.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbMix.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdbMix.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.rdbMix.Location = new System.Drawing.Point(20, 155);
            this.rdbMix.Name = "rdbMix";
            this.rdbMix.Size = new System.Drawing.Size(211, 29);
            this.rdbMix.TabIndex = 3;
            this.rdbMix.TabStop = true;
            this.rdbMix.Text = "\tMix — Todos os temas";
            this.rdbMix.UseVisualStyleBackColor = false;
            // 
            // rdbCinema
            // 
            this.rdbCinema.AutoSize = true;
            this.rdbCinema.BackColor = System.Drawing.Color.Transparent;
            this.rdbCinema.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbCinema.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdbCinema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.rdbCinema.Location = new System.Drawing.Point(20, 115);
            this.rdbCinema.Name = "rdbCinema";
            this.rdbCinema.Size = new System.Drawing.Size(89, 29);
            this.rdbCinema.TabIndex = 2;
            this.rdbCinema.Text = "Cinema";
            this.rdbCinema.UseVisualStyleBackColor = false;
            // 
            // rdbHistoria
            // 
            this.rdbHistoria.AutoSize = true;
            this.rdbHistoria.BackColor = System.Drawing.Color.Transparent;
            this.rdbHistoria.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbHistoria.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdbHistoria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.rdbHistoria.Location = new System.Drawing.Point(20, 75);
            this.rdbHistoria.Name = "rdbHistoria";
            this.rdbHistoria.Size = new System.Drawing.Size(91, 29);
            this.rdbHistoria.TabIndex = 1;
            this.rdbHistoria.Text = "História";
            this.rdbHistoria.UseVisualStyleBackColor = false;
            // 
            // rdbDesporto
            // 
            this.rdbDesporto.AutoSize = true;
            this.rdbDesporto.BackColor = System.Drawing.Color.Transparent;
            this.rdbDesporto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbDesporto.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdbDesporto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.rdbDesporto.Location = new System.Drawing.Point(20, 35);
            this.rdbDesporto.Name = "rdbDesporto";
            this.rdbDesporto.Size = new System.Drawing.Size(105, 29);
            this.rdbDesporto.TabIndex = 0;
            this.rdbDesporto.Text = "Desporto";
            this.rdbDesporto.UseVisualStyleBackColor = false;
            this.rdbDesporto.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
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
            this.btnVoltar.Location = new System.Drawing.Point(142, 445);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(180, 50);
            this.btnVoltar.TabIndex = 3;
            this.btnVoltar.Text = "VOLTAR";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // btnComecar
            // 
            this.btnComecar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(255)))), ((int)(((byte)(57)))));
            this.btnComecar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComecar.FlatAppearance.BorderSize = 0;
            this.btnComecar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(200)))), ((int)(((byte)(20)))));
            this.btnComecar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(230)))), ((int)(((byte)(35)))));
            this.btnComecar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComecar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnComecar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(20)))));
            this.btnComecar.Location = new System.Drawing.Point(342, 445);
            this.btnComecar.Name = "btnComecar";
            this.btnComecar.Size = new System.Drawing.Size(300, 50);
            this.btnComecar.TabIndex = 2;
            this.btnComecar.Text = "COMEÇAR JOGO";
            this.btnComecar.UseVisualStyleBackColor = false;
            this.btnComecar.Click += new System.EventHandler(this.btnComecar_Click);
            // 
            // lblRodape
            // 
            this.lblRodape.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRodape.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(113)))), ((int)(((byte)(122)))));
            this.lblRodape.Location = new System.Drawing.Point(92, 520);
            this.lblRodape.Name = "lblRodape";
            this.lblRodape.Size = new System.Drawing.Size(600, 30);
            this.lblRodape.TabIndex = 4;
            this.lblRodape.Text = "UC00607 | CINEL | 2026 | Helena Lima";
            this.lblRodape.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmConfiguracao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(16)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(915, 734);
            this.Controls.Add(this.lblRodape);
            this.Controls.Add(this.btnComecar);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.grpTemas);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FrmConfiguracao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz - Novo Jogo";
            this.grpTemas.ResumeLayout(false);
            this.grpTemas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.GroupBox grpTemas;
        private System.Windows.Forms.RadioButton rdbCinema;
        private System.Windows.Forms.RadioButton rdbHistoria;
        private System.Windows.Forms.RadioButton rdbDesporto;
        private System.Windows.Forms.RadioButton rdbMix;
        private System.Windows.Forms.Button btnVoltar;
        private System.Windows.Forms.Button btnComecar;
        private System.Windows.Forms.Label lblRodape;
    }
}