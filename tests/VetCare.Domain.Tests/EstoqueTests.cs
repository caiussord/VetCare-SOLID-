using FluentAssertions;
using VetCare.Domain.Common;
using VetCare.Domain.Entities;

namespace VetCare.Domain.Tests;

public sealed class EstoqueTests
{
    [Fact]
    public void Deve_Reduzir_Estoque_Apos_Prescricao()
    {
        var medicamento = new Medicamento(Guid.NewGuid(), "Antibiotico", 10, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)));

        medicamento.Retirar(3, DateOnly.FromDateTime(DateTime.UtcNow));

        medicamento.Quantidade.Should().Be(7);
    }

    [Fact]
    public void Nao_Deve_Permitir_Estoque_Negativo()
    {
        var medicamento = new Medicamento(Guid.NewGuid(), "Anti-inflamatorio", 1, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)));

        var act = () => medicamento.Retirar(2, DateOnly.FromDateTime(DateTime.UtcNow));

        act.Should().Throw<DomainException>().WithMessage("*estoque suficiente*");
    }

    [Fact]
    public void Nao_Deve_Permitir_Medicamento_Vencido()
    {
        var medicamento = new Medicamento(Guid.NewGuid(), "Vermifugo", 5, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)));

        var act = () => medicamento.Retirar(1, DateOnly.FromDateTime(DateTime.UtcNow));

        act.Should().Throw<DomainException>().WithMessage("*vencido*");
    }
}
