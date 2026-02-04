using Microsoft.AspNetCore.Mvc;
using APIEstudo.API.Back.Feateres.Produto.CriarProduto;
using APIEstudo.API.Back.Domain.Interface;

namespace APIEstudo.API.Back.Feateres.Produto.CriarProduto
{
    [ApiController]
    [Route("api/produto")]
    public class CriarProdutoController : ControllerBase
    {
        private readonly CriarProdutoService _service;

        public CriarProdutoController(CriarProdutoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Criar(Produto produto)
        {
            await _service.CriarProduto(produto);

            var response = produto.ToCriarProdutoOut();

            return Ok(response);
        }

        
    }
}
