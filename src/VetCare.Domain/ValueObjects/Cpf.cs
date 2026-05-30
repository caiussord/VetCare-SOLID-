using System.Text.RegularExpressions;
using VetCare.Domain.Common;

namespace VetCare.Domain.ValueObjects;

public sealed record Cpf
{
    private static readonly Regex RegexCpf = new("^\\d{11}$", RegexOptions.Compiled);

    public Cpf(string valor)
    {
        var numeros = new string(valor.Where(char.IsDigit).ToArray());
        if (!RegexCpf.IsMatch(numeros))
        {
            throw new DomainException("CPF invalido.");
        }

        Valor = numeros;
    }

    public string Valor { get; }

    public override string ToString() => Valor;
}
