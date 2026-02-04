using APIEstudo.API.Shared.Feateres;

namespace APIEstudo.API.Back.Feateres.Produto.CriarProduto
{
    public static class CriarProdutoMapper
    {
        public static CriarProdutoOut ToCriarProdutoOut(this Produto produto)
        {
            return new CriarProdutoOut
            {
                id = produto.id,
                nome = produto.nome,
                quantidade = produto.quantidade,
                preco = produto.preco
            };
        }
    }
}
