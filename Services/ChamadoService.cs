using SistemaChamados.Models;

namespace SistemaChamados.Services;

public class ChamadoService
{
    private readonly List<Chamado> _chamados = new();
    private int _proximoId = 1;

    public Chamado AbrirChamado(Cliente cliente, Categoria categoria, string descricao)
    {
        var chamado = new Chamado(_proximoId++, cliente, categoria, descricao);
        _chamados.Add(chamado);
        return chamado;
    }

    public void Atribuir(int idChamado, Tecnico tecnico)
    {
        var chamado = _chamados.FirstOrDefault(c => c.Id == idChamado);
        if (chamado == null) { Console.WriteLine("Chamado não encontrado"); return; }

        try { chamado.AtribuirTecnico(tecnico); Console.WriteLine("Atribuído com sucesso"); }
        catch (Exception ex) { Console.WriteLine($"Erro: {ex.Message}"); }
    }

    public void Encerrar(int idChamado, string motivo)
    {
        var chamado = _chamados.FirstOrDefault(c => c.Id == idChamado);
        if (chamado == null) { Console.WriteLine("Chamado não encontrado"); return; }

        try { chamado.Encerrar(motivo); Console.WriteLine("Encerrado com sucesso"); }
        catch (Exception ex) { Console.WriteLine($"Erro: {ex.Message}"); }
    }

    public List<Chamado> ListarTodos() => new(_chamados);
    public List<Chamado> ListarAbertos() => _chamados.Where(c => !c.EstaEncerrado()).ToList();

    public List<Chamado> ListarPorTecnico(Tecnico tecnico)
        => _chamados.Where(c => c.TecnicoAtribuido == tecnico).ToList();
}