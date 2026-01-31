namespace SistemaChamados.Models;

public class Categoria
{
    public int Id { get; }
    public string Nome { get; } = string.Empty;
    public string Descricao { get; } = string.Empty;

    public Categoria(int id, string nome, string descricao)
    {
        Id = id;
        Nome = nome;
        Descricao = descricao;
    }

    public override string ToString() => Nome;
}