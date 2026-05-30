using VetCare.Domain.Common;

namespace VetCare.Domain.ValueObjects;

public readonly record struct Dinheiro
{
    public Dinheiro(decimal valor)
    {
        if (valor < 0)
        {
            throw new DomainException("Valor monetario nao pode ser negativo.");
        }

        Valor = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
    }

    public decimal Valor { get; }
}
