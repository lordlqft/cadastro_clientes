// só para validar o e-mail verificando se segue o padrão exemplo@exemplo.com
using System.ComponentModel.DataAnnotations;

namespace ClienteApi.Model;

public class Cliente
{
    private int _idCliente;
    private string _nome = string.Empty;
    private string _cpf = string.Empty;
    private string _email = string.Empty;
    private string? _telefone;
    private DateOnly? _dataNascimento;

    public int IdCliente
    {
        get
        {
            return _idCliente;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("ID inválido.");
            }

            _idCliente = value;
        }
    }

    public string Nome
    {
        get
        {
            return _nome;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Nome obrigatório.");
            }

            if (value.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Nome deve possuir no máximo 100 caracteres."
                );
            }

            _nome = value.Trim();
        }
    }

    public string Cpf
    {
        get
        {
            return _cpf;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("CPF obrigatório.");
            }

            value = value.Trim();

            if (value.Length != 11)
            {
                throw new ArgumentException(
                    "CPF deve possuir 11 dígitos."
                );
            }

            foreach (char caractere in value)
            {
                if (caractere < '0' || caractere > '9')
                {
                    throw new ArgumentException(
                        "CPF deve possuir somente números."
                    );
                }
            }

            _cpf = value;
        }
    }

    public string Email
    {
        get
        {
            return _email;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("E-mail obrigatório.");
            }

            value = value.Trim().ToLowerInvariant();

            if (value.Length > 150)
            {
                throw new ArgumentException(
                    "E-mail deve possuir no máximo 150 caracteres."
                );
            }

            if (!new EmailAddressAttribute().IsValid(value))
            {
                throw new ArgumentException("E-mail inválido.");
            }

            _email = value;
        }
    }

    public string? Telefone
    {
        get
        {
            return _telefone;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _telefone = null;
            }
            else
            {
                if (value.Trim().Length > 15)
                {
                    throw new ArgumentException(
                        "Telefone deve possuir no máximo 15 caracteres."
                    );
                }

                _telefone = value.Trim();
            }
        }
    }

    public DateOnly? DataNascimento
    {
        get
        {
            return _dataNascimento;
        }
        private set
        {
            if (value > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "Data de nascimento não pode ser futura."
                );
            }

            _dataNascimento = value;
        }
    }

    public bool Ativo { get; private set; }

    public Cliente(
        int idCliente,
        string nome,
        string cpf,
        string email,
        string? telefone,
        DateOnly? dataNascimento,
        bool ativo)
    {
        IdCliente = idCliente;
        Nome = nome;
        Cpf = cpf;
        Email = email;
        Telefone = telefone;
        DataNascimento = dataNascimento;
        Ativo = ativo;
    }

    public Cliente(
        string nome,
        string cpf,
        string email,
        string? telefone,
        DateOnly? dataNascimento)
    {
        IdCliente = 0;
        Nome = nome;
        Cpf = cpf;
        Email = email;
        Telefone = telefone;
        DataNascimento = dataNascimento;
        Ativo = true;
    }
}