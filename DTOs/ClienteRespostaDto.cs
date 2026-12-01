using ClienteApi.Model;

namespace ClienteApi.DTOs;

public class ClienteRespostaDto
{
    public int IdCliente { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string? Telefone { get; private set; }
    public DateOnly? DataNascimento { get; private set; }
    public bool Ativo { get; private set; }

    public ClienteRespostaDto(
        int idCliente,
        string nome,
        string email,
        string? telefone,
        DateOnly? dataNascimento,
        bool ativo)
    {
        IdCliente = idCliente;
        Nome = nome;
        Email = email;
        Telefone = telefone;
        DataNascimento = dataNascimento;
        Ativo = ativo;
    }

    public static ClienteRespostaDto DeCliente(Cliente cliente)
    {
        return new ClienteRespostaDto(
            cliente.IdCliente,
            cliente.Nome,
            cliente.Email,
            cliente.Telefone,
            cliente.DataNascimento,
            cliente.Ativo
        );
    }
}