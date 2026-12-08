using MySqlConnector;
using Senac_CadastroProdutos.Backend.Data;
using Senac_CadastroProdutos.Backend.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senac_CadastroProdutos.Backend.Repository;

public static class CategoriaRepository
{
    /// <summary>
    /// Consulta as categorias cadastradas e retorna uma lista de objetos Categoria.
    /// </summary>
    public static List<Categoria> ListarCategorias()
    {
        List<Categoria> categorias = new List<Categoria>();

        string sql = "SELECT id, nome FROM categoria ORDER BY nome;";

        using (MySqlCommand comando = new MySqlCommand(sql))
        {
            using (MySqlDataReader reader = Banco.ExecutarConsulta(comando))
            {
                while (reader.Read())
                {
                    Categoria categoria = new Categoria();

                    categoria.Id = reader.GetInt32("id");
                    categoria.Nome = reader.GetString("nome");

                    categorias.Add(categoria);
                }
            }
        }

        return categorias;
    }
}
