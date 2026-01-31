namespace SistemaChamados.Models;

public class Cliente : Usuario
{
    public string Cpf { get; }

    public Cliente(int id, string nome, string email, string telefone, string cpf)
        : base(id, nome, email, telefone)
    {
        Cpf = cpf;
    }

    public override string ToString() => $"Cliente → {base.ToString()} | CPF: {Cpf}";
}