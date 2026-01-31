using SistemaChamados.Interfaces;

namespace SistemaChamados.Models;

public class Chamado : IEncerravel
{
    public int Id { get; }
    public Cliente Cliente { get; }
    public Tecnico? TecnicoAtribuido { get; private set; }
    public Categoria Categoria { get; }
    public string DescricaoProblema { get; } = string.Empty;
    public string Status { get; private set; } = "ABERTO";
    public DateTime DataAbertura { get; } = DateTime.Now;
    public DateTime? DataEncerramento { get; private set; }
    private readonly List<HistoricoChamado> _historico = new();

    public IReadOnlyList<HistoricoChamado> Historico => _historico.AsReadOnly();

    public Chamado(int id, Cliente cliente, Categoria categoria, string descricaoProblema)
    {
        Id = id;
        Cliente = cliente;
        Categoria = categoria;
        DescricaoProblema = descricaoProblema;
        AdicionarHistorico("Chamado aberto");
    }

    public void AtribuirTecnico(Tecnico tecnico)
    {
        if (tecnico == null) throw new ArgumentNullException(nameof(tecnico));
        if (!tecnico.EstaDisponivel) throw new InvalidOperationException("Técnico ocupado");
        if (EstaEncerrado()) throw new InvalidOperationException("Chamado encerrado");

        TecnicoAtribuido = tecnico;
        tecnico.Atribuir();
        Status = "EM ANDAMENTO";
        AdicionarHistorico($"Atribuído a {tecnico.Nome}");
    }

    public void AdicionarHistorico(string descricao)
    {
        _historico.Add(new HistoricoChamado(descricao, TecnicoAtribuido));
    }

    public void Encerrar(string motivo)
    {
        if (EstaEncerrado()) throw new InvalidOperationException("Já encerrado");

        Status = "ENCERRADO";
        DataEncerramento = DateTime.Now;
        AdicionarHistorico($"Encerrado → {motivo}");

        if (TecnicoAtribuido != null) TecnicoAtribuido.Liberar();
    }

    public bool EstaEncerrado() => Status == "ENCERRADO";

    public override string ToString()
    {
        string tec = TecnicoAtribuido?.Nome ?? "—";
        return $"#{Id,-3} | {Status,-12} | {Cliente.Nome,-20} | {Categoria,-15} | Técnico: {tec}";
    }
}