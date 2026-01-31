using SistemaChamados.Models;
using SistemaChamados.Services;

namespace SistemaChamados;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Sistema de Chamados ===\n");

        var service = new ChamadoService();

        // Dados de exemplo
        var cli1 = new Cliente(1, "Maria", "maria@ex.com", "81 9999-0000", "123.456.789-00");
        var cli2 = new Cliente(2, "João", "joao@ex.com", "81 8888-1111", "987.654.321-00");

        var tec1 = new Tecnico(101, "Carlos", "carlos@sup.com", "81 7777-2222", "MAT001");
        var tec2 = new Tecnico(102, "Ana", "ana@sup.com", "81 6666-3333", "MAT002");

        var catHw = new Categoria(1, "Hardware", "Equipamentos físicos");
        var catSw = new Categoria(2, "Software", "Programas e sistemas");
        var catRede = new Categoria(3, "Rede", "Internet e conexões");

        // Chamados iniciais
        service.AbrirChamado(cli1, catHw, "Notebook não liga");
        service.AbrirChamado(cli2, catSw, "Erro no Windows");
        service.AbrirChamado(cli1, catRede, "Sem internet");

        while (true)
        {
            Console.WriteLine("\n1. Listar todos");
            Console.WriteLine("2. Listar abertos");
            Console.WriteLine("3. Atribuir técnico");
            Console.WriteLine("4. Encerrar chamado");
            Console.WriteLine("5. Chamados de um técnico");
            Console.WriteLine("0. Sair");
            Console.Write("→ ");

            if (!int.TryParse(Console.ReadLine(), out int op) || op == 0) break;

            switch (op)
            {
                case 1: Mostrar(service.ListarTodos()); break;
                case 2: Mostrar(service.ListarAbertos()); break;
                case 3:
                    Console.Write("ID do chamado: ");
                    if (int.TryParse(Console.ReadLine(), out int idAtrib))
                    {
                        Console.Write("Técnico (1=Carlos, 2=Ana): ");
                        int tec = int.Parse(Console.ReadLine() ?? "1");
                        service.Atribuir(idAtrib, tec == 1 ? tec1 : tec2);
                    }
                    break;
                case 4:
                    Console.Write("ID do chamado: ");
                    if (int.TryParse(Console.ReadLine(), out int idEnc))
                    {
                        Console.Write("Motivo: ");
                        string? motivo = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(motivo))
                            service.Encerrar(idEnc, motivo);
                    }
                    break;
                case 5:
                    Console.Write("Técnico (1=Carlos, 2=Ana): ");
                    int tecLista = int.Parse(Console.ReadLine() ?? "1");
                    Mostrar(service.ListarPorTecnico(tecLista == 1 ? tec1 : tec2));
                    break;
                default: Console.WriteLine("Opção inválida"); break;
            }
        }

        Console.WriteLine("\nFim.");
    }

    static void Mostrar(List<Chamado> lista)
    {
        if (lista.Count == 0) { Console.WriteLine("Nenhum chamado."); return; }

        foreach (var c in lista)
        {
            Console.WriteLine(c);
            Console.WriteLine("  Histórico:");
            foreach (var h in c.Historico) Console.WriteLine($"    {h}");
            Console.WriteLine();
        }
    }
}