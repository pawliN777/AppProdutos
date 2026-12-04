using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AppProdutos.Enums;


namespace AppProdutos.Entidades
{

    /// <summary>
    /// 
    /// </summary>
    public class Produto
    {
        #region Propriedades da classe

            public Guid Id { get; set; } = Guid.NewGuid();
            public string Nome { get; set; } = string.Empty;
            public decimal Preco { get; set; } = 0;
            public int Quantidade { get; set; } = 0;
            public DateTime DataHoraCadastro { get; set; } = DateTime.Now;
            public Categorias Categoria { get; set; }

        #endregion
    }
}