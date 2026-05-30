using VetCare.Application.Contracts;

namespace VetCare.Application.ACL;

public sealed class PagamentoAclService
{
    private readonly IPaymentGateway _gateway;

    public PagamentoAclService(IPaymentGateway gateway)
    {
        _gateway = gateway;
    }

    public Task<string> GerarCobrancaExternaAsync(Guid pagamentoId, decimal valor, CancellationToken cancellationToken = default)
        => _gateway.GerarCobrancaAsync(pagamentoId, valor, cancellationToken);
}
