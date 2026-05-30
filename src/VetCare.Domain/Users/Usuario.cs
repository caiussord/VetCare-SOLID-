namespace VetCare.Domain.Users;

public abstract class Usuario
{
    protected Usuario(Guid id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; }

    public virtual string Perfil => "Usuario";
}
