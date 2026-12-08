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
            string nome = txtNomeProduto.Text;
            int idCategoria = Convert.ToInt32(cbmCategoria.SelectedValue);
            decimal preco = Convert.ToDecimal(txtPreco.Text);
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
                preco,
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
    }
}
