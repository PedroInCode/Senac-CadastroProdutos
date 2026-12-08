using MySqlConnector;
using Senac_CadastroProdutos.Backend.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senac_CadastroProdutos.Backend.Model;

public class Categoria
{
    public int Id { get; set; }

    public string Nome { get; set; }
}
