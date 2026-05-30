using VetCare.Domain.Common;

namespace VetCare.Domain.Entities;

public sealed class Vacina
{
    public Vacina(Guid id, string nome, DateOnly validade)
    {
        Id = id;
        Nome = nome;
        Validade = validade;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public DateOnly Validade { get; private set; }

    public void ValidarAplicacao(DateOnly dataAplicacao)
    {
        if (Validade < dataAplicacao)
        {
            throw new DomainException("Vacina vencida nao pode ser aplicada.");
        }
    }
}
