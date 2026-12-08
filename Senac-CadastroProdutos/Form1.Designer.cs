namespace Senac_CadastroProdutos
{
    partial class frm_CadastroProdutos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNomeProduto = new Label();
            txtNomeProduto = new TextBox();
            lblImagem = new Label();
            picImagemProduto = new PictureBox();
            lblCategoria = new Label();
            gpbSituacao = new GroupBox();
            rbDesativado = new RadioButton();
            rbAtivado = new RadioButton();
            cbmCategoria = new ComboBox();
            lblPreco = new Label();
            txtPreco = new TextBox();
            lblQuantidade = new Label();
            nudQuantidade = new NumericUpDown();
            ofdProduto = new OpenFileDialog();
            btnSelecionar = new Button();
            btnSalvar = new Button();
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).BeginInit();
            gpbSituacao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            SuspendLayout();
            // 
            // lblNomeProduto
            // 
            lblNomeProduto.AutoSize = true;
            lblNomeProduto.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeProduto.ForeColor = Color.FromArgb(55, 65, 81);
            lblNomeProduto.Location = new Point(256, 24);
            lblNomeProduto.Name = "lblNomeProduto";
            lblNomeProduto.Size = new Size(123, 17);
            lblNomeProduto.TabIndex = 3;
            lblNomeProduto.Text = "Nome do Produto:";
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.BorderStyle = BorderStyle.FixedSingle;
            txtNomeProduto.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNomeProduto.Location = new Point(256, 48);
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(444, 26);
            txtNomeProduto.TabIndex = 4;
            txtNomeProduto.Text = "Produto X";
            // 
            // lblImagem
            // 
            lblImagem.AutoSize = true;
            lblImagem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblImagem.ForeColor = Color.FromArgb(55, 65, 81);
            lblImagem.Location = new Point(28, 24);
            lblImagem.Name = "lblImagem";
            lblImagem.Size = new Size(62, 17);
            lblImagem.TabIndex = 0;
            lblImagem.Text = "Imagem:";
            // 
            // picImagemProduto
            // 
            picImagemProduto.BackColor = Color.FromArgb(243, 244, 246);
            picImagemProduto.BorderStyle = BorderStyle.FixedSingle;
            picImagemProduto.Location = new Point(28, 48);
            picImagemProduto.Name = "picImagemProduto";
            picImagemProduto.Size = new Size(200, 190);
            picImagemProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picImagemProduto.TabIndex = 1;
            picImagemProduto.TabStop = false;
            picImagemProduto.Click += btnSelecionar_Click;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoria.ForeColor = Color.FromArgb(55, 65, 81);
            lblCategoria.Location = new Point(256, 94);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(71, 17);
            lblCategoria.TabIndex = 5;
            lblCategoria.Text = "Categoria:";
            // 
            // gpbSituacao
            // 
            gpbSituacao.Controls.Add(rbDesativado);
            gpbSituacao.Controls.Add(rbAtivado);
            gpbSituacao.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpbSituacao.ForeColor = Color.FromArgb(55, 65, 81);
            gpbSituacao.Location = new Point(476, 90);
            gpbSituacao.Name = "gpbSituacao";
            gpbSituacao.Size = new Size(224, 62);
            gpbSituacao.TabIndex = 7;
            gpbSituacao.TabStop = false;
            gpbSituacao.Text = "Situação";
            // 
            // rbDesativado
            // 
            rbDesativado.AutoSize = true;
            rbDesativado.Cursor = Cursors.Hand;
            rbDesativado.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbDesativado.ForeColor = Color.FromArgb(31, 41, 55);
            rbDesativado.Location = new Point(110, 26);
            rbDesativado.Name = "rbDesativado";
            rbDesativado.Size = new Size(91, 21);
            rbDesativado.TabIndex = 1;
            rbDesativado.Text = "Desativado";
            rbDesativado.UseVisualStyleBackColor = true;
            // 
            // rbAtivado
            // 
            rbAtivado.AutoSize = true;
            rbAtivado.Checked = true;
            rbAtivado.Cursor = Cursors.Hand;
            rbAtivado.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbAtivado.ForeColor = Color.FromArgb(31, 41, 55);
            rbAtivado.Location = new Point(16, 26);
            rbAtivado.Name = "rbAtivado";
            rbAtivado.Size = new Size(70, 21);
            rbAtivado.TabIndex = 0;
            rbAtivado.TabStop = true;
            rbAtivado.Text = "Ativado";
            rbAtivado.UseVisualStyleBackColor = true;
            // 
            // cbmCategoria
            // 
            cbmCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cbmCategoria.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbmCategoria.FormattingEnabled = true;
            cbmCategoria.Location = new Point(256, 118);
            cbmCategoria.Name = "cbmCategoria";
            cbmCategoria.Size = new Size(200, 27);
            cbmCategoria.TabIndex = 6;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = Color.FromArgb(55, 65, 81);
            lblPreco.Location = new Point(394, 172);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(46, 17);
            lblPreco.TabIndex = 10;
            lblPreco.Text = "Preço:";
            // 
            // txtPreco
            // 
            txtPreco.BorderStyle = BorderStyle.FixedSingle;
            txtPreco.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPreco.Location = new Point(394, 196);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(113, 26);
            txtPreco.TabIndex = 11;
            txtPreco.Text = "R$ 0,00";
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantidade.ForeColor = Color.FromArgb(55, 65, 81);
            lblQuantidade.Location = new Point(256, 172);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(84, 17);
            lblQuantidade.TabIndex = 8;
            lblQuantidade.Text = "Quantidade:";
            // 
            // nudQuantidade
            // 
            nudQuantidade.BorderStyle = BorderStyle.FixedSingle;
            nudQuantidade.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudQuantidade.Location = new Point(256, 196);
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(109, 26);
            nudQuantidade.TabIndex = 9;
            // 
            // ofdProduto
            // 
            ofdProduto.FileName = "openFileDialog1";
            ofdProduto.Filter = "Imagens (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Todos os arquivos (*.*)|*.*";
            ofdProduto.Title = "Selecionar imagem do produto";
            // 
            // btnSelecionar
            // 
            btnSelecionar.BackColor = Color.FromArgb(239, 246, 255);
            btnSelecionar.Cursor = Cursors.Hand;
            btnSelecionar.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnSelecionar.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnSelecionar.FlatStyle = FlatStyle.Flat;
            btnSelecionar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelecionar.ForeColor = Color.FromArgb(29, 78, 216);
            btnSelecionar.Location = new Point(28, 250);
            btnSelecionar.Name = "btnSelecionar";
            btnSelecionar.Size = new Size(200, 36);
            btnSelecionar.TabIndex = 2;
            btnSelecionar.Text = "Selecionar Imagem";
            btnSelecionar.UseVisualStyleBackColor = false;
            btnSelecionar.Click += btnSelecionar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(37, 99, 235);
            btnSalvar.Cursor = Cursors.Hand;
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(550, 250);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(150, 36);
            btnSalvar.TabIndex = 12;
            btnSalvar.Text = "Salvar Produto";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // frm_CadastroProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(728, 310);
            Controls.Add(btnSalvar);
            Controls.Add(btnSelecionar);
            Controls.Add(nudQuantidade);
            Controls.Add(lblQuantidade);
            Controls.Add(txtPreco);
            Controls.Add(lblPreco);
            Controls.Add(cbmCategoria);
            Controls.Add(gpbSituacao);
            Controls.Add(lblCategoria);
            Controls.Add(picImagemProduto);
            Controls.Add(lblImagem);
            Controls.Add(txtNomeProduto);
            Controls.Add(lblNomeProduto);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frm_CadastroProdutos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Produto";
            Load += frm_CadastroProdutos_Load;
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).EndInit();
            gpbSituacao.ResumeLayout(false);
            gpbSituacao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNomeProduto;
        private TextBox txtNomeProduto;
        private Label lblImagem;
        private PictureBox picImagemProduto;
        private Label lblCategoria;
        private GroupBox gpbSituacao;
        private ComboBox cbmCategoria;
        private RadioButton rbAtivado;
        private RadioButton rbDesativado;
        private Label lblPreco;
        private TextBox txtPreco;
        private Label lblQuantidade;
        private NumericUpDown nudQuantidade;
        private OpenFileDialog ofdProduto;
        private Button btnSelecionar;
        private Button btnSalvar;
    }
}