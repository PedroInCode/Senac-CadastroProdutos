using Senac_CadastroProdutos.Backend.Model;
using Senac_CadastroProdutos.Backend.Repository;

namespace Senac_CadastroProdutos
{
    public partial class frm_CadastroProdutos : Form
    {
        public frm_CadastroProdutos()
        {
            InitializeComponent();
        }
        private void frm_CadastroProdutos_Load(object sender, EventArgs e)
        {
            this.cbmCategoria.DataSource = CategoriaRepository.ListarCategorias();
            this.cbmCategoria.DisplayMember = "Nome";
            this.cbmCategoria.ValueMember = "Id";

            this.cbmCategoria.SelectedIndex = -1;

            this.txtPreco.Text = $"{0:C2}";
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            ofdProduto.InitialDirectory = "C:\\";
            ofdProduto.Title = "Selecione uma Imagem";
            ofdProduto.FileName = "";
            ofdProduto.Filter = "Arquivos de Imagem (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            ofdProduto.ShowDialog();

            if (ofdProduto.FileName != "")
            {
                string caminhoArquivo = ofdProduto.FileName;

                picImagemProduto.Image = System.Drawing.Image.FromFile(caminhoArquivo);
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            ValidarCampos();

            string nome = txtNomeProduto.Text;
            int idCategoria = Convert.ToInt32(cbmCategoria.SelectedValue);
            decimal precoProduto = Convert.ToDecimal(txtPreco.Text);
            int quantidade = Convert.ToInt32(nudQuantidade.Value);

            //Recuperando a situação do produto (Ativo ou Inativo) com base no RadioButton selecionado
            bool situacao = rbAtivado.Checked;

            //Recuperando a imagem do produto como um array de bytes (Blob)
            byte[] imagemBlob = File.ReadAllBytes(ofdProduto.FileName);

            //Recuperando a URL da imagem do produto (caso seja uma URL externa)
            string? strImagem = ofdProduto.FileName != "" ? ofdProduto.FileName : null;

            Produto produto = new Produto(
                nome,
                idCategoria,
                precoProduto,
                quantidade,
                situacao,
                strImagem,
                imagemBlob,
                ""
            );

            if(ProdutoRepository.CadastrarProduto(produto) > 0)
            {
                MessageBox.Show("Produto salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Erro ao salvar o produto.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNomeProduto.Text))
            {
                MessageBox.Show("O campo Nome do Produto é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomeProduto.Focus();
                return;
            }
            if (cbmCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione uma categoria para o produto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbmCategoria.Focus();
                return;
            }
            if (nudQuantidade.Value <= 0)
            {
                MessageBox.Show("A quantidade do produto deve ser maior que zero.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudQuantidade.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPreco.Text) || !decimal.TryParse(txtPreco.Text, out decimal preco) || preco <= 0)
            {
                MessageBox.Show("Informe um preço válido para o produto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPreco.Focus();
                return;
            }
        }
    }
}
