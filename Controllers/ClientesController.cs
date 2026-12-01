using ClienteApi.DTOs;
using ClienteApi.Services;
using Microsoft.AspNetCore.Mvc;
namespace ClienteApi.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _service;
    public ClientesController(ClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteRespostaDto>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}