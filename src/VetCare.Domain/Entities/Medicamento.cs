using VetCare.Domain.Common;

namespace VetCare.Domain.Entities;

public sealed class Medicamento
{
    public Medicamento(Guid id, string nome, int quantidade, DateOnly dataValidade)
    {
        if (quantidade < 0)
        {
            throw new DomainException("Quantidade inicial invalida.");
        }

        Id = id;
        Nome = nome;
        Quantidade = quantidade;
        DataValidade = dataValidade;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public int Quantidade { get; private set; }
    public DateOnly DataValidade { get; private set; }

    public void Retirar(int quantidade, DateOnly dataReferencia)
    {
        if (DataValidade < dataReferencia)
        {
            throw new DomainException("Medicamento vencido nao pode ser prescrito.");
        }

        if (quantidade <= 0)
        {
            throw new DomainException("Quantidade para retirada deve ser positiva.");
        }

        if (Quantidade < quantidade)
        {
            throw new DomainException("Medicamento sem estoque suficiente.");
        }

        Quantidade -= quantidade;
    }
}
