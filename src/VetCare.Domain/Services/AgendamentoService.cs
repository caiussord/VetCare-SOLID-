using VetCare.Domain.Common;
using VetCare.Domain.Entities;
using VetCare.Domain.Repositories;

namespace VetCare.Domain.Services;

public sealed class AgendamentoService
{
    private readonly IConsultaRepository _consultaRepository;
    private readonly IPetRepository _petRepository;

    // SRP: este servico concentra apenas regras de agendamento de consulta.
    // DIP/Low Coupling: depende de abstrações de repositorio, nao de infraestrutura concreta.
    public AgendamentoService(IConsultaRepository consultaRepository, IPetRepository petRepository)
    {
        _consultaRepository = consultaRepository;
        _petRepository = petRepository;
    }

    public async Task AgendarAsync(Consulta consulta, CancellationToken cancellationToken = default)
    {
        var pet = await _petRepository.ObterPorIdAsync(consulta.PetId, cancellationToken);
        if (pet is null)
        {
            throw new DomainException("Nao deve agendar consulta para pet inexistente.");
        }

        var existeConflito = await _consultaRepository.ExisteConflitoAsync(consulta.VeterinarioId, consulta.DataConsulta, cancellationToken);
        if (existeConflito)
        {
            throw new DomainException("Nao deve agendar horario ocupado.");
        }

        pet.AgendarConsulta(consulta);
        await _consultaRepository.AdicionarAsync(consulta, cancellationToken);
    }
}
