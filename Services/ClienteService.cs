using ClienteApi.DTOs;
using ClienteApi.Model;
using ClienteApi.Repositories;

namespace ClienteApi.Services;

public class ClienteService
{
    private readonly ClienteRepository _repository;

    public ClienteService(ClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ClienteRespostaDto>> ListarAtivosAsync()
    {
        List<Cliente> clientes =
            await _repository.ListarAtivosAsync();

        List<ClienteRespostaDto> clientesDto =
            new List<ClienteRespostaDto>();

        foreach (Cliente cliente in clientes)
        {
            ClienteRespostaDto clienteDto =
                ClienteRespostaDto.DeCliente(cliente);

            clientesDto.Add(clienteDto);
        }

        return clientesDto;
    }
}