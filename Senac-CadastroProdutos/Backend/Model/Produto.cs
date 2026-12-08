namespace Senac_CadastroProdutos.Backend.Model;

public class Produto
{
    private int _id;
    private string _nome;
    private int _quantidade;
    private bool _ativo;

    // Imagem do produto
    private string _imgUrl;
    private byte[] _imgBlob;
    private string _imgServidor;

    private string _categoria;
    private Categoria _categoriaObj;

    
}
