using VetCare.Domain.Common;
using VetCare.Domain.Entities;

namespace VetCare.Domain.Factories;

public static class ConsultaFactory
{
    // Factory: concentra a criacao valida de Consulta e estado inicial Agendada.
    public static Consulta Criar(DateTime dataConsulta, Guid veterinarioId, Guid petId, string observacoes)
    {
        if (veterinarioId == Guid.Empty)
        {
            throw new DomainException("Veterinario invalido.");
        }

        if (petId == Guid.Empty)
        {
            throw new DomainException("Pet invalido.");
        }

        return new Consulta(Guid.NewGuid(), dataConsulta, veterinarioId, petId, observacoes);
    }
}
