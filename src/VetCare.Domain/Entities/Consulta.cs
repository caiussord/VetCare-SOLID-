using VetCare.Domain.Common;

namespace VetCare.Domain.Entities;

public sealed class Consulta
{
    public Consulta(Guid id, DateTime dataConsulta, Guid veterinarioId, Guid petId, string observacoes)
    {
        Id = id;
        DataConsulta = dataConsulta;
        VeterinarioId = veterinarioId;
        PetId = petId;
        Observacoes = observacoes;
        Status = ConsultaStatus.Agendada;
    }

    public Guid Id { get; private set; }
    public DateTime DataConsulta { get; private set; }
    public Guid VeterinarioId { get; private set; }
    public Guid PetId { get; private set; }
    public ConsultaStatus Status { get; private set; }
    public string Observacoes { get; private set; }

    public void Cancelar(DateTime agora)
    {
        if (Status == ConsultaStatus.Realizada)
        {
            throw new DomainException("Consulta ja realizada.");
        }

        if (DataConsulta <= agora.AddHours(2))
        {
            throw new DomainException("Cancelamento deve ocorrer com no minimo 2 horas de antecedencia.");
        }

        Status = ConsultaStatus.Cancelada;
    }

    public void Concluir()
    {
        if (Status == ConsultaStatus.Cancelada)
        {
            throw new DomainException("Consulta cancelada nao pode ser concluida.");
        }

        Status = ConsultaStatus.Realizada;
    }
}
