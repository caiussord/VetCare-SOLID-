using VetCare.Domain.ValueObjects;

namespace VetCare.Domain.Entities;

public sealed class Tutor
{
    public Tutor(Guid id, string nome, Cpf cpf, string telefone, Endereco endereco)
    {
        Id = id;
        Nome = nome;
        Cpf = cpf;
        Telefone = telefone;
        Endereco = endereco;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public Cpf Cpf { get; private set; }
    public string Telefone { get; private set; }
    public Endereco Endereco { get; private set; }
}
