using ClienteApi.Data;
using ClienteApi.Model;
using Npgsql;

namespace ClienteApi.Repositories;

public class ClienteRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public ClienteRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<Cliente>> ListarAtivosAsync()
    {
        List<Cliente> clientes = new List<Cliente>();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT
                id_cliente,
                nome,
                cpf,
                email,
                telefone,
                data_nascimento,
                ativo
            FROM cliente
            WHERE ativo = TRUE
            ORDER BY nome, id_cliente;
            """;

        await using NpgsqlCommand comando =
            new NpgsqlCommand(sql, conexao);

        await using NpgsqlDataReader leitor =
            await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            int idCliente = leitor.GetInt32(0);
            string nome = leitor.GetString(1);
            string cpf = leitor.GetString(2);
            string email = leitor.GetString(3);
            string? telefone = null;
            DateOnly? dataNascimento = null;
            bool ativo = leitor.GetBoolean(6);

            if (!leitor.IsDBNull(4))
            {
                telefone = leitor.GetString(4);
            }

            if (!leitor.IsDBNull(5))
            {
                dataNascimento = leitor.GetFieldValue<DateOnly>(5);
            }

            Cliente cliente = new Cliente(
                idCliente,
                nome,
                cpf,
                email,
                telefone,
                dataNascimento,
                ativo
            );

            clientes.Add(cliente);
        }

        return clientes;
    }
}
