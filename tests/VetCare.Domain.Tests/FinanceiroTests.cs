using FluentAssertions;
using VetCare.Domain.Common;
using VetCare.Domain.Entities;
using VetCare.Domain.Factories;
using VetCare.Domain.ValueObjects;

namespace VetCare.Domain.Tests;

public sealed class FinanceiroTests
{
    [Fact]
    public void Deve_Gerar_Cobranca_Apos_Consulta()
    {
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddDays(1), Guid.NewGuid(), Guid.NewGuid(), "Cardio");
        consulta.Concluir();

        var pagamento = Pagamento.GerarParaConsulta(consulta, new Dinheiro(120.50m), DateTime.UtcNow);

        pagamento.ConsultaId.Should().Be(consulta.Id);
        pagamento.Valor.Valor.Should().Be(120.50m);
    }

    [Fact]
    public void Nao_Deve_Gerar_Cobranca_De_Consulta_Cancelada()
    {
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddHours(8), Guid.NewGuid(), Guid.NewGuid(), "Dermato");
        consulta.Cancelar(DateTime.UtcNow);

        var act = () => Pagamento.GerarParaConsulta(consulta, new Dinheiro(70m), DateTime.UtcNow);

        act.Should().Throw<DomainException>().WithMessage("*cancelada*");
    }
}
