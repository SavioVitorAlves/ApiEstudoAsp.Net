using APIEstudo.API.Back.Infrastructure.Data;
using APIEstudo.API.Back.Domain.Interface;

namespace APIEstudo.API.Back.Feateres.Produto.CriarProduto
{
    public class CriarProdutoService : IProdutoService
    {
        private readonly AppDbContext _context;

        public CriarProdutoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CriarProduto(Produto produto)
        {
            _context.Add(produto);
            await _context.SaveChangesAsync();
        }
    }
}
