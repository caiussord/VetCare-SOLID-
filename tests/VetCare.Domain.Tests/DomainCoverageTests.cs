using FluentAssertions;
using Moq;
using VetCare.Domain.Common;
using VetCare.Domain.Entities;
using VetCare.Domain.Factories;
using VetCare.Domain.Repositories;
using VetCare.Domain.Services;
using VetCare.Domain.Users;
using VetCare.Domain.ValueObjects;

namespace VetCare.Domain.Tests;

public sealed class DomainCoverageTests
{
    [Fact]
    public void Cpf_Deve_Normalizar_Valor_Valido()
    {
        var cpf = new Cpf("123.456.789-01");
        cpf.Valor.Should().Be("12345678901");
        cpf.ToString().Should().Be("12345678901");
    }

    [Fact]
    public void Cpf_Deve_Lancar_Quando_Invalido()
    {
        var act = () => new Cpf("123");
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Dinheiro_Deve_Lancar_Quando_Negativo()
    {
        var act = () => new Dinheiro(-1m);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tutor_Deve_Ser_Criado_Com_ValueObjects()
    {
        var endereco = new Endereco("Rua A", "100", "Centro", "Sao Paulo", "SP", "01000-000");
        var tutor = new Tutor(Guid.NewGuid(), "Ana", new Cpf("12345678901"), "11999999999", endereco);

        tutor.Nome.Should().Be("Ana");
        tutor.Cpf.Valor.Should().Be("12345678901");
        tutor.Endereco.Cidade.Should().Be("Sao Paulo");
    }

    [Fact]
    public void Usuarios_Devem_Expor_Perfil_Polimorfico()
    {
        Usuario vet = new Veterinario(Guid.NewGuid(), "Dr. Joao", "CRMV-1");
        Usuario rec = new Recepcionista(Guid.NewGuid(), "Bia");
        Usuario adm = new Administrador(Guid.NewGuid(), "Carlos");

        vet.Perfil.Should().Be("Veterinario");
        rec.Perfil.Should().Be("Recepcionista");
        adm.Perfil.Should().Be("Administrador");
    }

    [Fact]
    public void Prontuario_Deve_Ser_Criado_Por_Veterinario()
    {
        var vet = new Veterinario(Guid.NewGuid(), "Dra. Lu", "CRMV-2");
        var prontuario = Prontuario.CriarPorVeterinario(vet, Guid.NewGuid(), "Paciente estavel", DateTime.UtcNow);

        prontuario.VeterinarioId.Should().Be(vet.Id);
        prontuario.Descricao.Should().Be("Paciente estavel");
    }

    [Fact]
    public void Prontuario_Nao_Deve_Ser_Criado_Por_Nao_Veterinario()
    {
        Usuario usuario = new Recepcionista(Guid.NewGuid(), "Bia");
        var act = () => Prontuario.CriarPorVeterinario(usuario, Guid.NewGuid(), "Texto", DateTime.UtcNow);

        act.Should().Throw<DomainException>().WithMessage("*Apenas veterinarios*");
    }

    [Fact]
    public void Pet_Deve_Aplicar_Vacina_Valida()
    {
        var pet = new Pet(Guid.NewGuid(), "Thor", "Canino", "SRD", new DateOnly(2022, 1, 1), Guid.NewGuid());
        var vacina = new Vacina(Guid.NewGuid(), "V10", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)));

        pet.AplicarVacina(vacina, DateOnly.FromDateTime(DateTime.UtcNow));

        pet.Vacinas.Should().HaveCount(1);
    }

    [Fact]
    public void Pet_Nao_Deve_Aplicar_Vacina_Vencida()
    {
        var pet = new Pet(Guid.NewGuid(), "Thor", "Canino", "SRD", new DateOnly(2022, 1, 1), Guid.NewGuid());
        var vacina = new Vacina(Guid.NewGuid(), "V10", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)));

        var act = () => pet.AplicarVacina(vacina, DateOnly.FromDateTime(DateTime.UtcNow));

        act.Should().Throw<DomainException>().WithMessage("*Vacina vencida*");
    }

    [Fact]
    public void Pet_Deve_Adicionar_Prontuario()
    {
        var pet = new Pet(Guid.NewGuid(), "Nina", "Felino", "Siames", new DateOnly(2021, 3, 2), Guid.NewGuid());
        var vet = new Veterinario(Guid.NewGuid(), "Dr. Leo", "CRMV-3");
        var prontuario = Prontuario.CriarPorVeterinario(vet, pet.Id, "Alergia controlada", DateTime.UtcNow);

        pet.AdicionarProntuario(prontuario);

        pet.Prontuarios.Should().ContainSingle();
    }

    [Fact]
    public void Pet_Deve_Lancar_Quando_Tutor_Invalido()
    {
        var act = () => new Pet(Guid.NewGuid(), "Nina", "Felino", "Siames", new DateOnly(2021, 3, 2), Guid.Empty);
        act.Should().Throw<DomainException>().WithMessage("*tutor valido*");
    }

    [Fact]
    public void Consulta_Nao_Deve_Concluir_Quando_Cancelada()
    {
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddHours(5), Guid.NewGuid(), Guid.NewGuid(), "Teste");
        consulta.Cancelar(DateTime.UtcNow);

        var act = () => consulta.Concluir();

        act.Should().Throw<DomainException>().WithMessage("*cancelada*");
    }

    [Fact]
    public void Consulta_Nao_Deve_Cancelar_Quando_Realizada()
    {
        var consulta = ConsultaFactory.Criar(DateTime.UtcNow.AddHours(5), Guid.NewGuid(), Guid.NewGuid(), "Teste");
        consulta.Concluir();

        var act = () => consulta.Cancelar(DateTime.UtcNow);

        act.Should().Throw<DomainException>().WithMessage("*ja realizada*");
    }

    [Fact]
    public void ConsultaFactory_Deve_Lancar_Quando_Veterinario_Invalido()
    {
        var act = () => ConsultaFactory.Criar(DateTime.UtcNow.AddDays(1), Guid.Empty, Guid.NewGuid(), "Obs");
        act.Should().Throw<DomainException>().WithMessage("*Veterinario invalido*");
    }

    [Fact]
    public void ConsultaFactory_Deve_Lancar_Quando_Pet_Invalido()
    {
        var act = () => ConsultaFactory.Criar(DateTime.UtcNow.AddDays(1), Guid.NewGuid(), Guid.Empty, "Obs");
        act.Should().Throw<DomainException>().WithMessage("*Pet invalido*");
    }

    [Fact]
    public async Task EstoqueService_Deve_Atualizar_Repositorio()
    {
        var medicamento = new Medicamento(Guid.NewGuid(), "Antibiotico", 10, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(20)));
        var repo = new Mock<IMedicamentoRepository>();
        repo.Setup(x => x.ObterPorIdAsync(medicamento.Id, It.IsAny<CancellationToken>())).ReturnsAsync(medicamento);

        var sut = new EstoqueService(repo.Object);

        await sut.PrescreverAsync(medicamento.Id, 2, DateOnly.FromDateTime(DateTime.UtcNow));

        repo.Verify(x => x.AtualizarAsync(medicamento, It.IsAny<CancellationToken>()), Times.Once);
        medicamento.Quantidade.Should().Be(8);
    }

    [Fact]
    public async Task EstoqueService_Deve_Lancar_Quando_Medicamento_Nao_Encontrado()
    {
        var repo = new Mock<IMedicamentoRepository>();
        repo.Setup(x => x.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Medicamento?)null);

        var sut = new EstoqueService(repo.Object);
        var act = () => sut.PrescreverAsync(Guid.NewGuid(), 1, DateOnly.FromDateTime(DateTime.UtcNow));

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
