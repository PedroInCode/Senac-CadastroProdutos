using MySqlConnector;
using Senac_CadastroProdutos.Backend.Data;
using Senac_CadastroProdutos.Backend.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senac_CadastroProdutos.Backend.Repository;

public class ProdutoRepository
{
    public static int CadastrarProduto(Produto produto)
    {
        string sql = @"
        INSERT INTO produto
        (
            nome,
            categoria,
            preco,
            quantidade,
            ativo,
            imagemUrl,
            imagemBlob,
            imagemServidor
        )
        VALUES
        (
            @nome,
            @categoria,
            @preco,
            @quantidade,
            @ativo,
            @imagemUrl,
            @imagemBlob,
            @imagemServidor
        );

        SELECT LAST_INSERT_ID();
    ";

        using (MySqlCommand comando = new MySqlCommand(sql))
        {
            comando.Parameters.AddWithValue("@nome", produto.Nome);
            comando.Parameters.AddWithValue("@categoria", produto.IdCategoria);
            comando.Parameters.AddWithValue("@preco", produto.Preco);
            comando.Parameters.AddWithValue("@quantidade", produto.Quantidade);
            comando.Parameters.AddWithValue("@ativo", produto.Ativo);

            comando.Parameters.AddWithValue(
                "@imagemUrl",
                (object)produto.ImagemUrl ?? DBNull.Value
            );

            comando.Parameters.Add("@imagemBlob", MySqlDbType.LongBlob).Value =
                (object)produto.ImagemBlob ?? DBNull.Value;

            comando.Parameters.AddWithValue(
                "@imagemServidor",
                (object)produto.ImagemServidor ?? DBNull.Value
            );

            return Banco.ExecutarComandoRetornandoId(comando);
        }
    }
}
