namespace VetCare.Domain.Users;

public sealed class Administrador : Usuario
{
    public Administrador(Guid id, string nome) : base(id, nome)
    {
    }

    public override string Perfil => "Administrador";
}
