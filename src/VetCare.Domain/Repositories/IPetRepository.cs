using VetCare.Domain.Entities;

namespace VetCare.Domain.Repositories;

public interface IPetRepository
{
    Task<Pet?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Pet pet, CancellationToken cancellationToken = default);
}
