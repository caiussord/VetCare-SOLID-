using VetCare.Domain.Entities;
using VetCare.Domain.Repositories;

namespace VetCare.Domain.Services;

public sealed class EstoqueService
{
    private readonly IMedicamentoRepository _medicamentoRepository;

    public EstoqueService(IMedicamentoRepository medicamentoRepository)
    {
        _medicamentoRepository = medicamentoRepository;
    }

    public async Task PrescreverAsync(Guid medicamentoId, int quantidade, DateOnly dataReferencia, CancellationToken cancellationToken = default)
    {
        var medicamento = await _medicamentoRepository.ObterPorIdAsync(medicamentoId, cancellationToken)
            ?? throw new InvalidOperationException("Medicamento nao encontrado.");

        medicamento.Retirar(quantidade, dataReferencia);
        await _medicamentoRepository.AtualizarAsync(medicamento, cancellationToken);
    }
}
