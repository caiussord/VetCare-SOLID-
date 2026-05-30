using FluentAssertions;
using Moq;
using VetCare.Domain.Common;
using VetCare.Domain.Entities;
using VetCare.Domain.Factories;
using VetCare.Domain.Repositories;
using VetCare.Domain.Services;

namespace VetCare.Domain.Tests;

public sealed class ConsultaTests
{
    [Fact]
    public async Task Deve_Agendar_Consulta_Valida()
    {
        var petId = Guid.NewGuid();
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddDays(1), Guid.NewGuid(), petId, "Rotina");

        var petRepo = new Mock<IPetRepository>();
        petRepo.Setup(x => x.ObterPorIdAsync(petId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Pet(petId, "Thor", "Canino", "SRD", new DateOnly(2021, 1, 10), Guid.NewGuid()));

        var consultaRepo = new Mock<IConsultaRepository>();
        consultaRepo.Setup(x => x.ExisteConflitoAsync(consulta.VeterinarioId, consulta.DataConsulta, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var sut = new AgendamentoService(consultaRepo.Object, petRepo.Object);

        await sut.AgendarAsync(consulta);

        consultaRepo.Verify(x => x.AdicionarAsync(consulta, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Deve_Cancelar_Consulta_Valida()
    {
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddHours(5), Guid.NewGuid(), Guid.NewGuid(), "Check-up");

        consulta.Cancelar(DateTime.UtcNow);

        consulta.Status.Should().Be(ConsultaStatus.Cancelada);
    }

    [Fact]
    public async Task Nao_Deve_Agendar_Horario_Ocupado()
    {
        var petId = Guid.NewGuid();
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddDays(1), Guid.NewGuid(), petId, "Retorno");
        var pet = new Pet(petId, "Luna", "Felino", "Persa", new DateOnly(2020, 7, 1), Guid.NewGuid());

        var petRepo = new Mock<IPetRepository>();
        petRepo.Setup(x => x.ObterPorIdAsync(petId, It.IsAny<CancellationToken>())).ReturnsAsync(pet);

        var consultaRepo = new Mock<IConsultaRepository>();
        consultaRepo.Setup(x => x.ExisteConflitoAsync(consulta.VeterinarioId, consulta.DataConsulta, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var sut = new AgendamentoService(consultaRepo.Object, petRepo.Object);

        var act = () => sut.AgendarAsync(consulta);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*horario ocupado*");
    }

    [Fact]
    public async Task Nao_Deve_Agendar_Consulta_Para_Pet_Inexistente()
    {
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddDays(1), Guid.NewGuid(), Guid.NewGuid(), "Emergencia");

        var petRepo = new Mock<IPetRepository>();
        petRepo.Setup(x => x.ObterPorIdAsync(consulta.PetId, It.IsAny<CancellationToken>())).ReturnsAsync((Pet?)null);

        var consultaRepo = new Mock<IConsultaRepository>();
        var sut = new AgendamentoService(consultaRepo.Object, petRepo.Object);

        var act = () => sut.AgendarAsync(consulta);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*pet inexistente*");
    }

    [Fact]
    public void Nao_Deve_Cancelar_Consulta_Fora_Do_Prazo()
    {
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddMinutes(30), Guid.NewGuid(), Guid.NewGuid(), "Urgente");

        var act = () => consulta.Cancelar(DateTime.UtcNow);

        act.Should().Throw<DomainException>().WithMessage("*2 horas de antecedencia*");
    }
}
