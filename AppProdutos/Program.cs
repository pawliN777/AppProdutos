using AppProdutos.Services;

Console.WriteLine("SISTEMA PARA CONTROLE DE PRODUTO");

var produtoService = new ProdutoService();

produtoService.CadastrarProduto();

Console.ReadKey();