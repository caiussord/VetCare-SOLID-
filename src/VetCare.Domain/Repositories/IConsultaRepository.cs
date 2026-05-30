using VetCare.Domain.Entities;

namespace VetCare.Domain.Repositories;

public interface IConsultaRepository
{
    Task<bool> ExisteConflitoAsync(Guid veterinarioId, DateTime dataConsulta, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Consulta consulta, CancellationToken cancellationToken = default);
    Task<Consulta?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
}
