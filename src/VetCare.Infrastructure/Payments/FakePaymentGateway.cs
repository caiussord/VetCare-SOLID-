using VetCare.Application.Contracts;

namespace VetCare.Infrastructure.Payments;

public sealed class FakePaymentGateway : IPaymentGateway
{
    public Task<string> GerarCobrancaAsync(Guid pagamentoId, decimal valor, CancellationToken cancellationToken = default)
    {
        return Task.FromResult($"charge-{pagamentoId:N}-{valor:0.00}");
    }
}
