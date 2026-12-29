using FgvVendas.Application.DTOs.Pedidos;
using FgvVendas.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FgvVendas.Api.Controllers
{
    [Route("api/pedidos")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _service;

        public PedidosController(PedidoService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePedidoRequest request)
        {
            var pedido = await _service.CreateAsync(request);
            
            return Created($"/api/pedidos/{pedido.CodPedido}", pedido);
        }
    }
}
