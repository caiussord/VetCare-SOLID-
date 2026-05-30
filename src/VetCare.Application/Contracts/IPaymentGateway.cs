namespace VetCare.Application.Contracts;

public interface IPaymentGateway
{
    Task<string> GerarCobrancaAsync(Guid pagamentoId, decimal valor, CancellationToken cancellationToken = default);
}
