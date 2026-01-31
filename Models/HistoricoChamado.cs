namespace SistemaChamados.Models;

public class HistoricoChamado
{
    public DateTime Data { get; } = DateTime.Now;
    public string Descricao { get; } = string.Empty;
    public Tecnico? Responsavel { get; }

    public HistoricoChamado(string descricao, Tecnico? responsavel)
    {
        Descricao = descricao;
        Responsavel = responsavel;
    }

    public override string ToString()
    {
        string tec = Responsavel?.Nome ?? "Sistema";
        return $"{Data:dd/MM/yyyy HH:mm} | {tec} → {Descricao}";
    }
}