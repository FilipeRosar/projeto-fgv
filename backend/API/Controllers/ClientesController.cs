using FgvVendas.Application.DTOs.Clientes;
using FgvVendas.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FgvVendas.Api.Controllers
{
    [Route("api/clientes")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _service;

        public ClientesController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{codCliente:int}")]
        public async Task<IActionResult> GetById(int codCliente)
        {
            return Ok(await _service.GetByIdAsync(codCliente));
        }

        [HttpGet("cnpj")]
        public async Task<IActionResult> GetByCnpj([FromQuery] string cnpj)
        {
            return Ok(await _service.GetByCNPJAsync(cnpj));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateClienteRequest request)
        {
            var cliente = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById),
                new { codCliente = cliente.CodCliente },
                cliente);
        }
    }
}
