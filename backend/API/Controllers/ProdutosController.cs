using FgvVendas.Application.DTOs.Produtos;
using FgvVendas.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FgvVendas.Api.Controllers
{
    [Route("api/produtos")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly ProdutoService _service;

        public ProdutosController(ProdutoService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var produtos = await _service.GetAllAsync();
            return Ok(produtos);
        }
        [HttpGet("{codProduto:int}")]
        public async Task<IActionResult> GetById(int codProduto)
        {
            var produto = await _service.GetByIdAsync(codProduto);
            return Ok(produto);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProdutoRequest request)
        {
            var produto = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById),
                new { codProduto = produto.CodProduto }, produto);
        }
    }
}
