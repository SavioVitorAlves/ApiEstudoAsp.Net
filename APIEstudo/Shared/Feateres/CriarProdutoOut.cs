namespace APIEstudo.API.Shared.Feateres
{
    public class CriarProdutoOut
    {
        public int id { get; set; }
        public string nome { get; set; } = string.Empty;
        public int quantidade { get; set; }
        public double? preco { get; set; }
    }
}
