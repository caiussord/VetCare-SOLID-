using VetCare.Domain.Entities;

namespace VetCare.Domain.Repositories;

public interface ITutorRepository
{
    Task<Tutor?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
}
