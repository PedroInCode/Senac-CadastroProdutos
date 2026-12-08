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

    }
}
