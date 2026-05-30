using VetCare.Domain.Common;

namespace VetCare.Domain.Entities;

public sealed class Pet
{
    private readonly List<Consulta> _consultas = [];
    private readonly List<Vacina> _vacinas = [];
    private readonly List<Prontuario> _prontuarios = [];

    public Pet(Guid id, string nome, string especie, string raca, DateOnly dataNascimento, Guid tutorId)
    {
        if (tutorId == Guid.Empty)
        {
            throw new DomainException("Pet deve possuir tutor valido.");
        }

        Id = id;
        Nome = nome;
        Especie = especie;
        Raca = raca;
        DataNascimento = dataNascimento;
        TutorId = tutorId;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Especie { get; private set; }
    public string Raca { get; private set; }
    public DateOnly DataNascimento { get; private set; }
    public Guid TutorId { get; private set; }

    public IReadOnlyCollection<Consulta> Consultas => _consultas.AsReadOnly();
    public IReadOnlyCollection<Vacina> Vacinas => _vacinas.AsReadOnly();
    public IReadOnlyCollection<Prontuario> Prontuarios => _prontuarios.AsReadOnly();

    // High Cohesion: comportamentos clinicos do agregado Pet ficam no proprio agregado.
    public void AgendarConsulta(Consulta consulta) => _consultas.Add(consulta);

    public void AdicionarProntuario(Prontuario prontuario) => _prontuarios.Add(prontuario);

    public void AplicarVacina(Vacina vacina, DateOnly dataAplicacao)
    {
        vacina.ValidarAplicacao(dataAplicacao);
        _vacinas.Add(vacina);
    }
}
