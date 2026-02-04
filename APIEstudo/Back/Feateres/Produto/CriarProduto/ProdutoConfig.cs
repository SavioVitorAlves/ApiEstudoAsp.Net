using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIEstudo.API.Back.Feateres.Produto.CriarProduto
{
    public class ProdutoConfig : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> produto)
        {
            produto.ToTable("produtos");
            produto.HasKey(x => x.id);
            produto.Property(c => c.id).ValueGeneratedNever();

            produto.Property(x => x.nome).IsRequired().HasMaxLength(100);
            produto.Property(x => x.preco).HasPrecision(18, 2);
        }
    }
}
