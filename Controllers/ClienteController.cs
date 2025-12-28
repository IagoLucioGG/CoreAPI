using Core.DTOs;
using Core.Models;
using Core.Response.DTO;
using Core.Service;
using Microsoft.AspNetCore.Mvc;

namespace Core.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class ClienteController : ControllerBase
{
    private readonly IClienteService _service;

    public ClienteController(IClienteService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ClienteDTO dto)
    {
        var resultado = await _service.CadastrarCliente(dto);

        return Ok(
            ResponseModel<ClienteResponseDTO>.Ok(
                "Cliente cadastrado com sucesso.",
                resultado
            )
        );
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var resultado = await _service.ListClientes();

        return Ok(
            ResponseModel<List<ClienteResponseDTO>>.Ok(
                "Consulta realizada com sucesso.",
                resultado
            )
        );
    }
}

}