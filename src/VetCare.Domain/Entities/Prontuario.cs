using VetCare.Domain.Common;
using VetCare.Domain.Users;

namespace VetCare.Domain.Entities;

public sealed class Prontuario
{
    public Prontuario(Guid id, Guid petId, Guid veterinarioId, string descricao, DateTime dataRegistro)
    {
        Id = id;
        PetId = petId;
        VeterinarioId = veterinarioId;
        Descricao = descricao;
        DataRegistro = dataRegistro;
    }

    public Guid Id { get; private set; }
    public Guid PetId { get; private set; }
    public Guid VeterinarioId { get; private set; }
    public string Descricao { get; private set; }
    public DateTime DataRegistro { get; private set; }

    public static Prontuario CriarPorVeterinario(Usuario usuario, Guid petId, string descricao, DateTime dataRegistro)
    {
        if (usuario is not Veterinario vet)
        {
            throw new DomainException("Apenas veterinarios podem registrar prontuarios.");
        }

        return new Prontuario(Guid.NewGuid(), petId, vet.Id, descricao, dataRegistro);
    }
}
