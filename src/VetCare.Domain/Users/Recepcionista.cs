namespace VetCare.Domain.Users;

public sealed class Recepcionista : Usuario
{
    public Recepcionista(Guid id, string nome) : base(id, nome)
    {
    }

    public override string Perfil => "Recepcionista";
}
