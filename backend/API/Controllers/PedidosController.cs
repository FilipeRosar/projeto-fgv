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
            
           return CreatedAtAction(nameof(GetById), new { codPedido = pedido.CodPedido }, pedido);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? codCliente,
            [FromQuery] DateOnly? dataInicio,
            [FromQuery] DateOnly? dataFim)
        {
            var pedidos = await _service.GetAllAsync(codCliente, dataInicio, dataFim);
            return Ok(pedidos);
        }
        [HttpGet("{codPedido:int}")]
        public async Task<IActionResult> GetById([FromRoute] int codPedido)
        {
            var pedido = await _service.GetByIdAsync(codPedido);
            return Ok(pedido);
        }
    }
}
