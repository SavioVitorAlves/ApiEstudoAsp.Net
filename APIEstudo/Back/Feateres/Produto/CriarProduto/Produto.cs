namespace APIEstudo.API.Back.Feateres.Produto.CriarProduto
{
    public class Produto 
    {
        public int id { get; set; }
        public string nome { get; set; } = string.Empty;
        public int quantidade { get; set; }
        public double? preco { get; set; }
    }
}
