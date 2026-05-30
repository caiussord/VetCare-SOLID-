using VetCare.Domain.Entities;

namespace VetCare.Domain.Repositories;

public interface IMedicamentoRepository
{
    Task<Medicamento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Medicamento medicamento, CancellationToken cancellationToken = default);
}
