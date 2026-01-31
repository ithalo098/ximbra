namespace SistemaChamados.Models;

public abstract class Usuario
{
    public int Id { get; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    protected Usuario(int id, string nome, string email, string telefone)
    {
        Id = id;
        Nome = nome;
        Email = email;
        Telefone = telefone;
    }

    public override string ToString() => $"ID: {Id} | {Nome} | {Email}";
}