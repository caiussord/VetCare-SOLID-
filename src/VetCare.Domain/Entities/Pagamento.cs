using VetCare.Domain.Common;
using VetCare.Domain.ValueObjects;

namespace VetCare.Domain.Entities;

public sealed class Pagamento
{
    public Pagamento(Guid id, Guid consultaId, Dinheiro valor, DateTime dataGeracao)
    {
        Id = id;
        ConsultaId = consultaId;
        Valor = valor;
        DataGeracao = dataGeracao;
        Status = "Pendente";
    }

    public Guid Id { get; private set; }
    public Guid ConsultaId { get; private set; }
    public Dinheiro Valor { get; private set; }
    public DateTime DataGeracao { get; private set; }
    public string Status { get; private set; }

    public static Pagamento GerarParaConsulta(Consulta consulta, Dinheiro valor, DateTime dataGeracao)
    {
        if (consulta.Status == ConsultaStatus.Cancelada)
        {
            throw new DomainException("Nao deve gerar cobranca de consulta cancelada.");
        }

        return new Pagamento(Guid.NewGuid(), consulta.Id, valor, dataGeracao);
    }
}
