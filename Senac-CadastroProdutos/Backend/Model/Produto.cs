namespace Senac_CadastroProdutos.Backend.Model;

public class Produto
{
    public Produto(string nome, int idCategoria, decimal preco, int quantidade, bool ativo, string imagemUrl, byte[] imagemBlob, string imagemServidor)
    {
        Nome = nome;
        IdCategoria = idCategoria;
        Preco = preco;
        Quantidade = quantidade;
        Ativo = ativo;
        ImagemUrl = imagemUrl;
        ImagemBlob = imagemBlob;
        ImagemServidor = imagemServidor;
    }

    public Produto(int id, string nome, int categoria, decimal preco, int quantidade, bool ativo, string imagemUrl, byte[] imagemBlob, string imagemServidor)
    {
        Id = id;
        Nome = nome;
        IdCategoria = categoria;
        Preco = preco;
        Quantidade = quantidade;
        Ativo = ativo;
        ImagemUrl = imagemUrl;
        ImagemBlob = imagemBlob;
        ImagemServidor = imagemServidor;
    }

    public int Id { get; set; }

    public string Nome { get; set; }

    public int IdCategoria { get; set; }

    public decimal Preco { get; set; }

    public int Quantidade { get; set; }

    public bool Ativo { get; set; }

    // Estratégia 1: URL externa
    public string ImagemUrl { get; set; }

    // Estratégia 2: Imagem armazenada no MySQL
    public byte[] ImagemBlob { get; set; }

    // Estratégia 3: URL do servidor
    public string ImagemServidor { get; set; }
}
