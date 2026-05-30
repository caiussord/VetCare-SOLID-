namespace VetCare.Domain.Users;

public sealed class Veterinario : Usuario
{
    public Veterinario(Guid id, string nome, string crmv) : base(id, nome)
    {
        Crmv = crmv;
    }

    public string Crmv { get; private set; }
    public override string Perfil => "Veterinario";
}
