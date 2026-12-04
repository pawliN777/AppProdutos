using AppProdutos.Entidades;
using AppProdutos.Enums;

namespace AppProdutos.Services
{
    /// <summary>
    /// Classe para captura dos dados do produto 
    /// informado pelo usuário
    /// </summary>
    public class ProdutoService
    {
        public void CadastrarProduto()
        {
            Console.WriteLine("\nCADASTRO DE PRODUTO:\n");

            var produto = new Produto();

            Console.Write("Nome       | ");
            produto.Nome = Console.ReadLine();

            Console.Write("Preço      | "); 
            produto.Preco = decimal.Parse(Console.ReadLine());    

            Console.Write("Quantidade | ");   
            produto.Quantidade = int.Parse(Console.ReadLine());

            Console.WriteLine("Categorias:");
            foreach (var item in Enum.GetValues<Categorias>())
            {
                Console.WriteLine($"\t {(int)item} - {item}");
            }

            Console.Write("Informe o código da categoria | ");
            produto.Categoria = (Categorias)int.Parse(Console.ReadLine());

            Console.WriteLine("\nDados do produto:");
            Console.WriteLine($"\tID          | {produto.Id}");
            Console.WriteLine($"\tNome        | {produto.Nome}");
            Console.WriteLine($"\tPreço       | {produto.Preco}");
            Console.WriteLine($"\tQuantidade  | {produto.Quantidade}");
            Console.WriteLine($"\tCategoria   | {produto.Categoria}");
            Console.WriteLine($"\tData e Hora | {produto.DataHoraCadastro}");
        }
    }
}