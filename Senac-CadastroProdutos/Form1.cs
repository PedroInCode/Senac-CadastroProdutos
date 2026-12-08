namespace Senac_CadastroProdutos
{
    public partial class frm_CadastroProdutos : Form
    {
        public frm_CadastroProdutos()
        {
            InitializeComponent();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            ofdProduto.InitialDirectory = "C:\\";
            ofdProduto.Title = "Selecione uma Imagem";
            ofdProduto.FileName = "";
            ofdProduto.Filter = "Arquivos de Imagem (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            ofdProduto.ShowDialog();
        }
    }
}
